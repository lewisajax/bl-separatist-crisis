using System.Globalization;
using System.IO;
using System.Xml;

namespace SeparatistCrisis.GunshipTest;

public sealed class RadioSettings
{
	public string Name;

	public string TransportTroop;

	public string PassengerTroop;

	public float MinDistance;

	public float MaxDistance;

	public float Cooldown;

	public int PassengerCount;

	public int AgentReserve;

	private static XmlDocument Read(string file)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.XmlResolver = null;
		using XmlReader reader = XmlReader.Create(file, new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			XmlResolver = null
		});
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	private static string Attr(XmlNode n, string k)
	{
		XmlAttribute xmlAttribute = n.Attributes[k];
		if (xmlAttribute == null || string.IsNullOrWhiteSpace(xmlAttribute.Value))
		{
			throw new InvalidDataException("Missing " + k);
		}
		return xmlAttribute.Value;
	}

	private static int Int(XmlNode n, string k)
	{
		if (!int.TryParse(Attr(n, k), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			throw new InvalidDataException(k);
		}
		return result;
	}

	private static float Float(XmlNode n, string k)
	{
		if (!float.TryParse(Attr(n, k), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result))
		{
			throw new InvalidDataException(k);
		}
		return result;
	}

	public static RadioSettings Load(string folder)
	{
		XmlNodeList xmlNodeList = Read(Path.Combine(folder, "swsc_abilitytemplates.xml")).SelectNodes("/AbilityTemplates/AbilityTemplate[@Id='laat_reinforcements']");
		if (xmlNodeList.Count != 1)
		{
			throw new InvalidDataException("Expected one reinforcement ability");
		}
		XmlNode n = xmlNodeList[0];
		string text = Attr(n, "EffectId");
		XmlNodeList xmlNodeList2 = Read(Path.Combine(folder, "swsc_triggeredeffects.xml")).SelectNodes("/TriggeredEffects/TriggeredEffect");
		XmlNode xmlNode = null;
		foreach (XmlNode item in xmlNodeList2)
		{
			if (Attr(item, "Id") == text)
			{
				if (xmlNode != null)
				{
					throw new InvalidDataException("Duplicate effect");
				}
				xmlNode = item;
			}
		}
		if (xmlNode == null || Attr(xmlNode, "Kind") != "GunshipTransport")
		{
			throw new InvalidDataException("Transport effect missing");
		}
		RadioSettings radioSettings = new RadioSettings();
		radioSettings.Name = Attr(n, "Name");
		radioSettings.Cooldown = Float(n, "Cooldown");
		radioSettings.MinDistance = Float(n, "MinDistance");
		radioSettings.MaxDistance = Float(n, "MaxDistance");
		radioSettings.TransportTroop = Attr(xmlNode, "TransportTroop");
		radioSettings.PassengerTroop = Attr(xmlNode, "PassengerTroop");
		radioSettings.PassengerCount = Int(xmlNode, "PassengerCount");
		radioSettings.AgentReserve = Int(xmlNode, "AgentReserve");
		RadioSettings radioSettings2 = radioSettings;
		if (radioSettings2.PassengerCount != 6 || radioSettings2.Cooldown < 10f || radioSettings2.Cooldown > 120f || radioSettings2.MinDistance < 2f || radioSettings2.MaxDistance < radioSettings2.MinDistance || radioSettings2.MaxDistance > 250f || radioSettings2.AgentReserve < 100 || radioSettings2.AgentReserve > 500)
		{
			throw new InvalidDataException("Unsupported transport configuration");
		}
		return radioSettings2;
	}

	public bool HasCapacity(int current, int max)
	{
		if (current >= 0 && max > AgentReserve)
		{
			return current <= max - AgentReserve - PassengerCount - 3;
		}
		return false;
	}
}
