using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties and inherited properties for the MacOS DMG (Apple Disk Image) App.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSDmgApp : MobileLobApp, IParsable
{
	/// <summary>When TRUE, indicates that the app's version will NOT be used to detect if the app is installed on a device. When FALSE, indicates that the app's version will be used to detect if the app is installed on a device. Set this to true for apps that use a self update feature. The default value is FALSE.</summary>
	public bool? IgnoreVersionDetection { get; set; }

	/// <summary>The list of .apps expected to be installed by the DMG (Apple Disk Image). This collection can contain a maximum of 500 elements.</summary>
	public List<MacOSIncludedApp>? IncludedApps { get; set; }

	/// <summary>ComplexType macOSMinimumOperatingSystem that indicates the minimum operating system applicable for the application.</summary>
	public MacOSMinimumOperatingSystem? MinimumSupportedOperatingSystem { get; set; }

	/// <summary>The bundleId of the primary .app in the DMG (Apple Disk Image). This maps to the CFBundleIdentifier in the app's bundle configuration.</summary>
	public string? PrimaryBundleId { get; set; }

	/// <summary>The version of the primary .app in the DMG (Apple Disk Image). This maps to the CFBundleShortVersion in the app's bundle configuration.</summary>
	public string? PrimaryBundleVersion { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSDmgApp" /> and sets the default values.
	/// </summary>
	public MacOSDmgApp()
	{
		OdataType = "#microsoft.graph.macOSDmgApp";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSDmgApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOSDmgApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSDmgApp();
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
				"ignoreVersionDetection",
				(IParseNode n) =>
				{
					IgnoreVersionDetection = n.GetBoolValue();
				}
			},
			{
				"includedApps",
				(IParseNode n) =>
				{
					IEnumerable<MacOSIncludedApp> collectionOfObjectValues = n.GetCollectionOfObjectValues<MacOSIncludedApp>((ParsableFactory<MacOSIncludedApp>)MacOSIncludedApp.CreateFromDiscriminatorValue);
					IncludedApps = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<MacOSIncludedApp>(collectionOfObjectValues) : null);
				}
			},
			{
				"minimumSupportedOperatingSystem",
				(IParseNode n) =>
				{
					MinimumSupportedOperatingSystem = n.GetObjectValue<MacOSMinimumOperatingSystem>((ParsableFactory<MacOSMinimumOperatingSystem>)MacOSMinimumOperatingSystem.CreateFromDiscriminatorValue);
				}
			},
			{
				"primaryBundleId",
				(IParseNode n) =>
				{
					PrimaryBundleId = n.GetStringValue();
				}
			},
			{
				"primaryBundleVersion",
				(IParseNode n) =>
				{
					PrimaryBundleVersion = n.GetStringValue();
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
		writer.WriteBoolValue("ignoreVersionDetection", IgnoreVersionDetection);
		writer.WriteCollectionOfObjectValues<MacOSIncludedApp>("includedApps", (IEnumerable<MacOSIncludedApp>)IncludedApps);
		writer.WriteObjectValue<MacOSMinimumOperatingSystem>("minimumSupportedOperatingSystem", MinimumSupportedOperatingSystem, Array.Empty<IParsable>());
		writer.WriteStringValue("primaryBundleId", PrimaryBundleId);
		writer.WriteStringValue("primaryBundleVersion", PrimaryBundleVersion);
	}
}
