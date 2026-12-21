using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties used to assign a macOS LOB app to a group.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOsLobAppAssignmentSettings : MobileAppAssignmentSettings, IParsable
{
	/// <summary>When TRUE, indicates that the app should be uninstalled when the device is removed from Intune. When FALSE, indicates that the app will not be uninstalled when the device is removed from Intune.</summary>
	public bool? UninstallOnDeviceRemoval { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOsLobAppAssignmentSettings" /> and sets the default values.
	/// </summary>
	public MacOsLobAppAssignmentSettings()
	{
		OdataType = "#microsoft.graph.macOsLobAppAssignmentSettings";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOsLobAppAssignmentSettings" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOsLobAppAssignmentSettings CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOsLobAppAssignmentSettings();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>(base.GetFieldDeserializers()) { 
		{
			"uninstallOnDeviceRemoval",
			(IParseNode n) =>
			{
				UninstallOnDeviceRemoval = n.GetBoolValue();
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
		writer.WriteBoolValue("uninstallOnDeviceRemoval", UninstallOnDeviceRemoval);
	}
}
