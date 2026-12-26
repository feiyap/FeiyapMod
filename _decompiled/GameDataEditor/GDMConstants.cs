namespace GameDataEditor;

public class GDMConstants
{
	public const string MetaDataFormat = "{0}{1}";

	public const string TypePrefix = "_gdeType_";

	public const string IsListPrefix = "_gdeIsList_";

	public const string SchemaPrefix = "_gdeSchema_";

	public const string SchemaKey = "_gdeSchema";

	public const string MetaDataFileName = "gde_meta_data";

	public const string ModDataFileName = "gde_mod_data.bytes";

	public const string ErrorLoadingValue = "Could not load {0} value from item name:{1}, field name:{2}!";

	public const string GDENotInitialized = "GDEManager is not initialized!";

	public const string ErrorSettingValue = "Could not save {0} value to item name:{1}, field name:{2}!";

	public const string ErrorSettingCustomValue = "Could not save {0} value to item name:{1}, field name:{2}, custom field name:{3}!";

	public const string ErrorResettingValue = "Could not reset item name:{0}, field name:{1}!";

	public const string ErrorResettingAll = "Could not reset all modified data. See following exception for details.";

	public const string ErrorResettingCustomValue = "Could not reset item name:{0}, field name:{1}, custom field name:{2}!";

	public const string ErrorTextAssetNull = "GDEInit: TextAsset is null!";

	public const string ErrorCorruptPrefFormat = "Corrupt preference file for: {0}";

	public const string ErrorNotBoolArrayFormat = "{0} is not a boolean array.";

	public const string ErrorNotArrayFormat = "{0} is not a {1} array.";

	public const string ErrorNotInitialized = "GDE Data Manager not initialized!";

	public const string WarningTryGetCustomObsolete = "This method is obsolete. To load a Custom type, call its constructor and pass the item key: var item = new GDEExampleData(my_key); If this warning is from a Generated GDE Data Class, Regenerate your data classes to fix this warning.";

	public const string ErrorSavingData = "Error saving modified data, see the following exception for details.";

	public const string ErrorLoadingSavedData = "Error loading modified data, see the following exception for details.";
}
