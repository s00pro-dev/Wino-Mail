using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// This topic provides descriptions of the declared methods, properties and relationships exposed by the macOSCustomConfiguration resource.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSCustomConfiguration : DeviceConfiguration, IParsable
{
	/// <summary>Payload. (UTF8 encoded byte array)</summary>
	public byte[]? Payload { get; set; }

	/// <summary>Payload file name (.mobileconfig</summary>
	public string? PayloadFileName { get; set; }

	/// <summary>Name that is displayed to the user.</summary>
	public string? PayloadName { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSCustomConfiguration" /> and sets the default values.
	/// </summary>
	public MacOSCustomConfiguration()
	{
		OdataType = "#microsoft.graph.macOSCustomConfiguration";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSCustomConfiguration" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOSCustomConfiguration CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSCustomConfiguration();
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
				"payload",
				(IParseNode n) =>
				{
					Payload = n.GetByteArrayValue();
				}
			},
			{
				"payloadFileName",
				(IParseNode n) =>
				{
					PayloadFileName = n.GetStringValue();
				}
			},
			{
				"payloadName",
				(IParseNode n) =>
				{
					PayloadName = n.GetStringValue();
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
		writer.WriteByteArrayValue("payload", Payload);
		writer.WriteStringValue("payloadFileName", PayloadFileName);
		writer.WriteStringValue("payloadName", PayloadName);
	}
}
