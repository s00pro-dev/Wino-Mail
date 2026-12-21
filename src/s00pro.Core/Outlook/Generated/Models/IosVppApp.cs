using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties and inherited properties for iOS Volume-Purchased Program (VPP) Apps.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosVppApp : MobileApp, IParsable
{
	/// <summary>The applicable iOS Device Type.</summary>
	public IosDeviceType? ApplicableDeviceType { get; set; }

	/// <summary>The store URL.</summary>
	public string? AppStoreUrl { get; set; }

	/// <summary>The Identity Name.</summary>
	public string? BundleId { get; set; }

	/// <summary>The supported License Type.</summary>
	public VppLicensingType? LicensingType { get; set; }

	/// <summary>The VPP application release date and time.</summary>
	public DateTimeOffset? ReleaseDateTime { get; set; }

	/// <summary>The total number of VPP licenses.</summary>
	public int? TotalLicenseCount { get; set; }

	/// <summary>The number of VPP licenses in use.</summary>
	public int? UsedLicenseCount { get; set; }

	/// <summary>Possible types of an Apple Volume Purchase Program token.</summary>
	public VppTokenAccountType? VppTokenAccountType { get; set; }

	/// <summary>The Apple Id associated with the given Apple Volume Purchase Program Token.</summary>
	public string? VppTokenAppleId { get; set; }

	/// <summary>The organization associated with the Apple Volume Purchase Program Token</summary>
	public string? VppTokenOrganizationName { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosVppApp" /> and sets the default values.
	/// </summary>
	public IosVppApp()
	{
		OdataType = "#microsoft.graph.iosVppApp";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosVppApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosVppApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosVppApp();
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
				"appStoreUrl",
				(IParseNode n) =>
				{
					AppStoreUrl = n.GetStringValue();
				}
			},
			{
				"applicableDeviceType",
				(IParseNode n) =>
				{
					ApplicableDeviceType = n.GetObjectValue<IosDeviceType>((ParsableFactory<IosDeviceType>)IosDeviceType.CreateFromDiscriminatorValue);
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
				"licensingType",
				(IParseNode n) =>
				{
					LicensingType = n.GetObjectValue<VppLicensingType>((ParsableFactory<VppLicensingType>)VppLicensingType.CreateFromDiscriminatorValue);
				}
			},
			{
				"releaseDateTime",
				(IParseNode n) =>
				{
					ReleaseDateTime = n.GetDateTimeOffsetValue();
				}
			},
			{
				"totalLicenseCount",
				(IParseNode n) =>
				{
					TotalLicenseCount = n.GetIntValue();
				}
			},
			{
				"usedLicenseCount",
				(IParseNode n) =>
				{
					UsedLicenseCount = n.GetIntValue();
				}
			},
			{
				"vppTokenAccountType",
				(IParseNode n) =>
				{
					VppTokenAccountType = n.GetEnumValue<VppTokenAccountType>();
				}
			},
			{
				"vppTokenAppleId",
				(IParseNode n) =>
				{
					VppTokenAppleId = n.GetStringValue();
				}
			},
			{
				"vppTokenOrganizationName",
				(IParseNode n) =>
				{
					VppTokenOrganizationName = n.GetStringValue();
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
		writer.WriteStringValue("appStoreUrl", AppStoreUrl);
		writer.WriteStringValue("bundleId", BundleId);
		writer.WriteObjectValue<VppLicensingType>("licensingType", LicensingType, Array.Empty<IParsable>());
		writer.WriteDateTimeOffsetValue("releaseDateTime", ReleaseDateTime);
		writer.WriteIntValue("totalLicenseCount", TotalLicenseCount);
		writer.WriteIntValue("usedLicenseCount", UsedLicenseCount);
		writer.WriteEnumValue<VppTokenAccountType>("vppTokenAccountType", VppTokenAccountType);
		writer.WriteStringValue("vppTokenAppleId", VppTokenAppleId);
		writer.WriteStringValue("vppTokenOrganizationName", VppTokenOrganizationName);
	}
}
