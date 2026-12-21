using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties and inherited properties for the macOS Microsoft Edge App.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSMicrosoftEdgeApp : MobileApp, IParsable
{
	/// <summary>The enum to specify the channels for Microsoft Edge apps.</summary>
	public MicrosoftEdgeChannel? Channel { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSMicrosoftEdgeApp" /> and sets the default values.
	/// </summary>
	public MacOSMicrosoftEdgeApp()
	{
		OdataType = "#microsoft.graph.macOSMicrosoftEdgeApp";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSMicrosoftEdgeApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOSMicrosoftEdgeApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSMicrosoftEdgeApp();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>(base.GetFieldDeserializers()) { 
		{
			"channel",
			(IParseNode n) =>
			{
				Channel = n.GetEnumValue<MicrosoftEdgeChannel>();
			}
		} };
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
		writer.WriteEnumValue<MicrosoftEdgeChannel>("channel", Channel);
	}
}
