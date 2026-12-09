using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Diagnostics;

#if EA_FACADE
using EAAPI = MDD4All.EAFacade.DataModels.Contracts;
#else
using EAAPI = EA;
#endif

#if EA_FACADE
namespace MDD4All.EAFacade.Manipulations
#else
namespace MDD4All.EnterpriseArchitect.Manipulations
#endif
{
	public static class DiagramObjectManipulationExtensions
	{
		private const string LabelTokenPrefix = "LBL=";

		// Label size (CX/CY) of a diagram object's label, e.g. of a port. (0, 0) if not set.
		public static Point GetLabelSize(this EAAPI.DiagramObject portDiagramObject)
		{
			return ReadLabelPoint(portDiagramObject, "CX", "CY");
		}

		// Label offset (OX/OY) of a diagram object's label, e.g. of a port. (0, 0) if not set.
		public static Point GetLabelOffset(this EAAPI.DiagramObject portDiagramObject)
		{
			return ReadLabelPoint(portDiagramObject, "OX", "OY");
		}

		// Sets only OX/OY inside the LBL= token; all other style tokens and label properties stay
		// unchanged. The LBL= token is created if it does not exist yet.
		public static void SetLabelOffset(this EAAPI.DiagramObject diagramObject, Point offset)
		{
			WriteLabelPoint(diagramObject, "OX", offset.X, "OY", offset.Y);
		}

		// Sets only CX/CY inside the LBL= token, see SetLabelOffset.
		public static void SetLabelSize(this EAAPI.DiagramObject diagramObject, Point size)
		{
			WriteLabelPoint(diagramObject, "CX", size.X, "CY", size.Y);
		}

		private static Point ReadLabelPoint(EAAPI.DiagramObject diagramObject, string xKey, string yKey)
		{
			Point result = new Point();

			List<string> styleTokens = SplitStyle(diagramObject.Style);
			string labelToken = styleTokens.FirstOrDefault(token => token.StartsWith(LabelTokenPrefix));

			if (!string.IsNullOrEmpty(labelToken))
			{
				List<string> labelProperties = SplitLabelProperties(labelToken);

				int.TryParse(FindLabelProperty(labelProperties, xKey), out int resultX);
				int.TryParse(FindLabelProperty(labelProperties, yKey), out int resultY);

				result.X = resultX;
				result.Y = resultY;
			}

			return result;
		}

		private static void WriteLabelPoint(EAAPI.DiagramObject diagramObject, string xKey, int xValue, string yKey, int yValue)
		{
			List<string> styleTokens = SplitStyle(diagramObject.Style);
			int labelIndex = styleTokens.FindIndex(token => token.StartsWith(LabelTokenPrefix));

			List<string> labelProperties;
			if (labelIndex >= 0)
			{
				labelProperties = SplitLabelProperties(styleTokens[labelIndex]);
			}
			else
			{
				labelProperties = new List<string>();
			}

			SetLabelProperty(labelProperties, xKey, xValue);
			SetLabelProperty(labelProperties, yKey, yValue);

			string newLabelToken = LabelTokenPrefix + string.Join(":", labelProperties);

			if (labelIndex >= 0)
			{
				styleTokens[labelIndex] = newLabelToken;
			}
			else
			{
				styleTokens.Add(newLabelToken);
			}

			diagramObject.Style = string.Join(";", styleTokens) + ";";
			diagramObject.Update();
		}

		private static List<string> SplitStyle(object style)
		{
			string styleText = style == null ? "" : style.ToString();

			return styleText.Split(new char[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries).ToList();
		}

		private static List<string> SplitLabelProperties(string labelToken)
		{
			string properties = labelToken.Substring(LabelTokenPrefix.Length);

			return properties.Split(new char[] { ':' }, System.StringSplitOptions.RemoveEmptyEntries).ToList();
		}

		private static string FindLabelProperty(List<string> labelProperties, string key)
		{
			string prefix = key + "=";

			string property = labelProperties.FirstOrDefault(current => current.StartsWith(prefix));

			return property?.Substring(prefix.Length);
		}

		private static void SetLabelProperty(List<string> labelProperties, string key, int value)
		{
			string prefix = key + "=";
			string newProperty = prefix + value;

			int index = labelProperties.FindIndex(current => current.StartsWith(prefix));
			if (index >= 0)
			{
				labelProperties[index] = newProperty;
			}
			else
			{
				labelProperties.Add(newProperty);
			}
		}
	}
}
