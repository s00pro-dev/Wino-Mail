using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties and inherited properties for iOS Line Of Business apps.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosLobApp : MobileLobApp, IParsable
{
	/// <summary>Contains properties of the possible iOS device types the mobile app can run on.</summary>
	public IosDeviceType? ApplicableDeviceType { get; set; }

	/// <summary>The build number of iOS Line of Business (LoB) app.</summary>
	public string? BuildNumber { get; set; }

	/// <summary>The Identity Name.</summary>
	public string? BundleId { get; set; }

	/// <summary>The expiration time.</summary>
	public DateTimeOffset? ExpirationDateTime { get; set; }

	/// <summary>The value for the minimum applicable operating system.</summary>
	public IosMinimumOperatingSystem? MinimumSupportedOperatingSystem { get; set; }

	/// <summary>The version number of iOS Line of Business (LoB) app.</summary>
	public string? VersionNumber { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosLobApp" /> and sets the default values.
	/// </summary>
	public IosLobApp()
	{
		OdataType = "#microsoft.graph.iosLobApp";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosLobApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosLobApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosLobApp();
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
				"applicableDeviceType",
				(IParseNode n) =>
				{
					ApplicableDeviceType = n.GetObjectValue<IosDeviceType>((ParsableFactory<IosDeviceType>)IosDeviceType.CreateFromDiscriminatorValue);
				}
			},
			{
				"buildNumber",
				(IParseNode n) =>
				{
					BuildNumber = n.GetStringValue();
				}
			},
			{
				"bundleId",
				(IParseNode n) =>
				{
					BundleId = n.GetStringValue();
				}
			},
			{
				"expirationDateTime",
				(IParseNode n) =>
				{
					ExpirationDateTime = n.GetDateTimeOffsetValue();
				}
			},
			{
				"minimumSupportedOperatingSystem",
				(IParseNode n) =>
				{
					MinimumSupportedOperatingSystem = n.GetObjectValue<IosMinimumOperatingSystem>((ParsableFactory<IosMinimumOperatingSystem>)IosMinimumOperatingSystem.CreateFromDiscriminatorValue);
				}
			},
			{
				"versionNumber",
				(IParseNode n) =>
				{
					VersionNumber = n.GetStringValue();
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
		writer.WriteObjectValue<IosDeviceType>("applicableDeviceType", ApplicableDeviceType, Array.Empty<IParsable>());
		writer.WriteStringValue("buildNumber", BuildNumber);
		writer.WriteStringValue("bundleId", BundleId);
		writer.WriteDateTimeOffsetValue("expirationDateTime", ExpirationDateTime);
		writer.WriteObjectValue<IosMinimumOperatingSystem>("minimumSupportedOperatingSystem", MinimumSupportedOperatingSystem, Array.Empty<IParsable>());
		writer.WriteStringValue("versionNumber", VersionNumber);
	}
}
