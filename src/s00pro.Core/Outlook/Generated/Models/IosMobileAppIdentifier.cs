#nullable enable
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// The identifier for an iOS app.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosMobileAppIdentifier : MobileAppIdentifier, IParsable
{
	/// <summary>The identifier for an app, as specified in the app store.</summary>
	public string? BundleId { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosMobileAppIdentifier" /> and sets the default values.
	/// </summary>
	public IosMobileAppIdentifier()
	{
		OdataType = "#microsoft.graph.iosMobileAppIdentifier";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosMobileAppIdentifier" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosMobileAppIdentifier CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosMobileAppIdentifier();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>(base.GetFieldDeserializers()) { 
		{
			"bundleId",
			(IParseNode n) =>
			{
				BundleId = n.GetStringValue();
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
		writer.WriteStringValue("bundleId", BundleId);
	}
}
