using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// A class containing the properties used for Group Assignment of an iOS LOB App Provisioning and Configuration.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosLobAppProvisioningConfigurationAssignment : Entity, IParsable
{
	/// <summary>The target group assignment defined by the admin.</summary>
	public DeviceAndAppManagementAssignmentTarget? Target { get; set; }

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosLobAppProvisioningConfigurationAssignment" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosLobAppProvisioningConfigurationAssignment CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosLobAppProvisioningConfigurationAssignment();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>(base.GetFieldDeserializers()) { 
		{
			"target",
			(IParseNode n) =>
			{
				Target = n.GetObjectValue<DeviceAndAppManagementAssignmentTarget>((ParsableFactory<DeviceAndAppManagementAssignmentTarget>)DeviceAndAppManagementAssignmentTarget.CreateFromDiscriminatorValue);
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
		writer.WriteObjectValue<DeviceAndAppManagementAssignmentTarget>("target", Target, Array.Empty<IParsable>());
	}
}
