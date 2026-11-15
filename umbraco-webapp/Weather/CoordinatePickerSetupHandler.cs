using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;

namespace umbraco_webapp.Weather;

/// <summary>
/// Makes sure every local database has the "Coordinate Picker" data type (FOX-19) and a Location
/// property on CityPage, so teammates get the picker without creating anything by hand.
/// Existing items are never changed.
/// </summary>
public class CoordinatePickerSetupHandler : INotificationAsyncHandler<UmbracoApplicationStartedNotification>
{
    /// <summary>Fixed key, so the CityPage export finds the same data type in every database.</summary>
    public static readonly Guid DataTypeKey = new("3f6c1a52-9b7e-4d0c-8a41-0f19c0de1919");

    public const string DataTypeName = "Coordinate Picker";
    public const string EditorUiAlias = "Fox.PropertyEditorUi.CoordinatePicker";
    public const string CityPageAlias = "cityPage";

    private readonly IRuntimeState _runtimeState;
    private readonly IDataTypeService _dataTypeService;
    private readonly IContentTypeService _contentTypeService;
    private readonly PropertyEditorCollection _propertyEditors;
    private readonly IConfigurationEditorJsonSerializer _configurationEditorJsonSerializer;
    private readonly IShortStringHelper _shortStringHelper;
    private readonly ILogger<CoordinatePickerSetupHandler> _logger;

    public CoordinatePickerSetupHandler(
        IRuntimeState runtimeState,
        IDataTypeService dataTypeService,
        IContentTypeService contentTypeService,
        PropertyEditorCollection propertyEditors,
        IConfigurationEditorJsonSerializer configurationEditorJsonSerializer,
        IShortStringHelper shortStringHelper,
        ILogger<CoordinatePickerSetupHandler> logger)
    {
        _runtimeState = runtimeState;
        _dataTypeService = dataTypeService;
        _contentTypeService = contentTypeService;
        _propertyEditors = propertyEditors;
        _configurationEditorJsonSerializer = configurationEditorJsonSerializer;
        _shortStringHelper = shortStringHelper;
        _logger = logger;
    }

    public async Task HandleAsync(UmbracoApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        // Skip while Umbraco is still being installed or upgraded.
        if (_runtimeState.Level != RuntimeLevel.Run)
        {
            return;
        }

        var dataType = await _dataTypeService.GetAsync(DataTypeKey) ?? await CreateDataTypeAsync();

        if (dataType == null)
        {
            return;
        }

        await EnsureLocationPropertyAsync(dataType);
    }

    private async Task<IDataType?> CreateDataTypeAsync()
    {
        if (!_propertyEditors.TryGet(Constants.PropertyEditors.Aliases.PlainString, out var editor))
        {
            _logger.LogWarning("Could not create the {DataType} data type: the plain string editor is missing", DataTypeName);
            return null;
        }

        var dataType = new DataType(editor, _configurationEditorJsonSerializer)
        {
            Key = DataTypeKey,
            Name = DataTypeName,
            EditorUiAlias = EditorUiAlias,
            DatabaseType = ValueStorageType.Nvarchar
        };

        var result = await _dataTypeService.CreateAsync(dataType, Constants.Security.SuperUserKey);

        if (!result.Success)
        {
            _logger.LogWarning("Could not create the {DataType} data type: {Status}", DataTypeName, result.Status);
            return null;
        }

        return result.Result;
    }

    private async Task EnsureLocationPropertyAsync(IDataType dataType)
    {
        // CityPage is imported by hand from UmbracoExports; nothing to do until it exists.
        var cityPage = _contentTypeService.Get(CityPageAlias);

        if (cityPage == null || cityPage.PropertyTypeExists(CityCoordinates.LocationAlias))
        {
            return;
        }

        var location = new PropertyType(_shortStringHelper, dataType, CityCoordinates.LocationAlias)
        {
            Name = "Location",
            Description = "Search for a place or enter coordinates. Used for the weather.",
            Variations = ContentVariation.Nothing,
            SortOrder = cityPage.PropertyTypes.Select(property => property.SortOrder).DefaultIfEmpty(-1).Max() + 1
        };

        cityPage.AddPropertyType(location);

        var result = await _contentTypeService.UpdateAsync(cityPage, Constants.Security.SuperUserKey);

        if (!result.Success)
        {
            _logger.LogWarning("Could not add the Location property to {ContentType}: {Status}", CityPageAlias, result.Result);
        }
    }
}
