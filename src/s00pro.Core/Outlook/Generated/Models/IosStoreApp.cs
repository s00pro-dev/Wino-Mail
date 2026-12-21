using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties and inherited properties for iOS store apps.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosStoreApp : MobileApp, IParsable
{
	/// <summary>Contains properties of the possible iOS device types the mobile app can run on.</summary>
	public IosDeviceType? ApplicableDeviceType { get; set; }

	/// <summary>The Apple App Store URL</summary>
	public string? AppStoreUrl { get; set; }

	/// <summary>The Identity Name.</summary>
	public string? BundleId { get; set; }

	/// <summary>The value for the minimum applicable operating system.</summary>
	public IosMinimumOperatingSystem? MinimumSupportedOperatingSystem { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosStoreApp" /> and sets the default values.
	/// </summary>
	public IosStoreApp()
	{
		OdataType = "#microsoft.graph.iosStoreApp";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosStoreApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosStoreApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosStoreApp();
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
				"minimumSupportedOperatingSystem",
				(IParseNode n) =>
				{
					MinimumSupportedOperatingSystem = n.GetObjectValue<IosMinimumOperatingSystem>((ParsableFactory<IosMinimumOperatingSystem>)IosMinimumOperatingSystem.CreateFromDiscriminatorValue);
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
		writer.WriteObjectValue<IosMinimumOperatingSystem>("minimumSupportedOperatingSystem", MinimumSupportedOperatingSystem, Array.Empty<IParsable>());
	}
}
