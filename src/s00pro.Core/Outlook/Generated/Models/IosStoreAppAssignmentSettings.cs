using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties used to assign an iOS Store mobile app to a group.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosStoreAppAssignmentSettings : MobileAppAssignmentSettings, IParsable
{
	/// <summary>When TRUE, indicates that the app can be uninstalled by the user. When FALSE, indicates that the app cannot be uninstalled by the user. By default, this property is set to null which internally is treated as TRUE.</summary>
	public bool? IsRemovable { get; set; }

	/// <summary>When TRUE, indicates that the app should be uninstalled when the device is removed from Intune. When FALSE, indicates that the app will not be uninstalled when the device is removed from Intune. By default, property is set to null which internally is treated as TRUE.</summary>
	public bool? UninstallOnDeviceRemoval { get; set; }

	/// <summary>This is the unique identifier (Id) of the VPN Configuration to apply to the app.</summary>
	public string? VpnConfigurationId { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosStoreAppAssignmentSettings" /> and sets the default values.
	/// </summary>
	public IosStoreAppAssignmentSettings()
	{
		OdataType = "#microsoft.graph.iosStoreAppAssignmentSettings";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosStoreAppAssignmentSettings" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosStoreAppAssignmentSettings CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosStoreAppAssignmentSettings();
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
				"isRemovable",
				(IParseNode n) =>
				{
					IsRemovable = n.GetBoolValue();
				}
			},
			{
				"uninstallOnDeviceRemoval",
				(IParseNode n) =>
				{
					UninstallOnDeviceRemoval = n.GetBoolValue();
				}
			},
			{
				"vpnConfigurationId",
				(IParseNode n) =>
				{
					VpnConfigurationId = n.GetStringValue();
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
		writer.WriteBoolValue("isRemovable", IsRemovable);
		writer.WriteBoolValue("uninstallOnDeviceRemoval", UninstallOnDeviceRemoval);
		writer.WriteStringValue("vpnConfigurationId", VpnConfigurationId);
	}
}
