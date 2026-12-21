using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties, inherited properties and actions for iOS mobile app configurations.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosMobileAppConfiguration : ManagedDeviceMobileAppConfiguration, IParsable
{
	/// <summary>mdm app configuration Base64 binary.</summary>
	public byte[]? EncodedSettingXml { get; set; }

	/// <summary>app configuration setting items.</summary>
	public List<AppConfigurationSettingItem>? Settings { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosMobileAppConfiguration" /> and sets the default values.
	/// </summary>
	public IosMobileAppConfiguration()
	{
		OdataType = "#microsoft.graph.iosMobileAppConfiguration";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosMobileAppConfiguration" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosMobileAppConfiguration CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosMobileAppConfiguration();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>(base.GetFieldDeserializers())
		{
			{
				"encodedSettingXml",
				(IParseNode n) =>
				{
					EncodedSettingXml = n.GetByteArrayValue();
				}
			},
			{
				"settings",
				(IParseNode n) =>
				{
					IEnumerable<AppConfigurationSettingItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<AppConfigurationSettingItem>((ParsableFactory<AppConfigurationSettingItem>)AppConfigurationSettingItem.CreateFromDiscriminatorValue);
					Settings = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<AppConfigurationSettingItem>(collectionOfObjectValues) : null);
				}
			}
		};
	}

	/// <summary>
	/// Serializes information the current object
	/// </summary>
	/// <param name="writer">Serialization writer to use to serialize this model</param>
	public override void Serialize(ISerializationWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.Serialize(writer);
		writer.WriteByteArrayValue("encodedSettingXml", EncodedSettingXml);
		writer.WriteCollectionOfObjectValues<AppConfigurationSettingItem>("settings", (IEnumerable<AppConfigurationSettingItem>)Settings);
	}
}
