using TMPro;

namespace ChronoArkMod.ModEditor;

public class LocalizationListEditorElement : ListEditorElement<LocalizationElement>
{
	public TextMeshProUGUI Key;

	public TMP_InputField Korean;

	public TMP_InputField English;

	public TMP_InputField Japanese;

	public TMP_InputField Chinese;

	public TMP_InputField Chinese_TW;

	public override void RefreshUI()
	{
		Key.text = Value.Key;
		Korean.text = Value.Korean;
		English.text = Value.English;
		Japanese.text = Value.Japanese;
		Chinese.text = Value.Chinese;
		Chinese_TW.text = Value.Chinese_TW;
	}

	public void KoreanChange(string New)
	{
		Value.Korean = New;
		Set(Value);
	}

	public void EnglishChange(string New)
	{
		Value.English = New;
		Set(Value);
	}

	public void JapaneseChange(string New)
	{
		Value.Japanese = New;
		Set(Value);
	}

	public void ChineseChange(string New)
	{
		Value.Chinese = New;
		Set(Value);
	}

	public void Chinese_TWChange(string New)
	{
		Value.Chinese_TW = New;
		Set(Value);
	}
}
