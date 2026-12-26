using System.Linq;
using System.Text;

namespace ChronoArkMod;

public static class JsonHelper
{
	private const string INDENT_STRING = "    ";

	public static string FormatJson(string str)
	{
		int num = 0;
		bool flag = false;
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < str.Length; i++)
		{
			char c = str[i];
			switch (c)
			{
			case '[':
			case '{':
				sb.Append(c);
				if (!flag)
				{
					sb.AppendLine();
					Enumerable.Range(0, ++num).ForEach(delegate
					{
						sb.Append("    ");
					});
				}
				break;
			case ']':
			case '}':
				if (!flag)
				{
					sb.AppendLine();
					Enumerable.Range(0, --num).ForEach(delegate
					{
						sb.Append("    ");
					});
				}
				sb.Append(c);
				break;
			case '"':
			{
				sb.Append(c);
				bool flag2 = false;
				int num2 = i;
				while (num2 > 0 && str[--num2] == '\\')
				{
					flag2 = !flag2;
				}
				if (!flag2)
				{
					flag = !flag;
				}
				break;
			}
			case ',':
				sb.Append(c);
				if (!flag)
				{
					sb.AppendLine();
					Enumerable.Range(0, num).ForEach(delegate
					{
						sb.Append("    ");
					});
				}
				break;
			case ':':
				sb.Append(c);
				if (!flag)
				{
					sb.Append(" ");
				}
				break;
			default:
				sb.Append(c);
				break;
			}
		}
		return sb.ToString();
	}
}
