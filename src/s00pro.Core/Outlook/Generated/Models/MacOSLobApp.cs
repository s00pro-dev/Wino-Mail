using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties and inherited properties for the macOS LOB App.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSLobApp : MobileLobApp, IParsable
{
	/// <summary>The build number of the package. This should match the package CFBundleShortVersionString of the .pkg file.</summary>
	public string? BuildNumber { get; set; }

	/// <summary>The primary bundleId of the package.</summary>
	public string? BundleId { get; set; }

	/// <summary>List of ComplexType macOSLobChildApp objects. Represents the apps expected to be installed by the package.</summary>
	public List<MacOSLobChildApp>? ChildApps { get; set; }

	/// <summary>When TRUE, indicates that the app's version will NOT be used to detect if the app is installed on a device. When FALSE, indicates that the app's version will be used to detect if the app is installed on a device. Set this to true for apps that use a self update feature. The default value is FALSE.</summary>
	public bool? IgnoreVersionDetection { get; set; }

	/// <summary>When TRUE, indicates that the app will be installed as managed (requires macOS 11.0 and other managed package restrictions). When FALSE, indicates that the app will be installed as unmanaged. The default value is FALSE.</summary>
	public bool? InstallAsManaged { get; set; }

	/// <summary>The MD5 hash codes. This is empty if the package was uploaded directly. If the Intune App Wrapping Tool is used to create a .intunemac, this value can be found inside the Detection.xml file.</summary>
	public List<string>? Md5Hash { get; set; }

	/// <summary>The chunk size for MD5 hash. This is '0' or empty if the package was uploaded directly. If the Intune App Wrapping Tool is used to create a .intunemac, this value can be found inside the Detection.xml file.</summary>
	public int? Md5HashChunkSize { get; set; }

	/// <summary>ComplexType macOSMinimumOperatingSystem that indicates the minimum operating system applicable for the application.</summary>
	public MacOSMinimumOperatingSystem? MinimumSupportedOperatingSystem { get; set; }

	/// <summary>The version number of the package. This should match the package CFBundleVersion in the packageinfo file.</summary>
	public string? VersionNumber { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSLobApp" /> and sets the default values.
	/// </summary>
	public MacOSLobApp()
	{
		OdataType = "#microsoft.graph.macOSLobApp";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSLobApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOSLobApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSLobApp();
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
				"childApps",
				(IParseNode n) =>
				{
					IEnumerable<MacOSLobChildApp> collectionOfObjectValues = n.GetCollectionOfObjectValues<MacOSLobChildApp>((ParsableFactory<MacOSLobChildApp>)MacOSLobChildApp.CreateFromDiscriminatorValue);
					ChildApps = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<MacOSLobChildApp>(collectionOfObjectValues) : null);
				}
			},
			{
				"ignoreVersionDetection",
				(IParseNode n) =>
				{
					IgnoreVersionDetection = n.GetBoolValue();
				}
			},
			{
				"installAsManaged",
				(IParseNode n) =>
				{
					InstallAsManaged = n.GetBoolValue();
				}
			},
			{
				"md5Hash",
				(IParseNode n) =>
				{
					IEnumerable<string> collectionOfPrimitiveValues = n.GetCollectionOfPrimitiveValues<string>();
					Md5Hash = ((collectionOfPrimitiveValues != null) ? IEnumerableExtensions.AsList<string>(collectionOfPrimitiveValues) : null);
				}
			},
			{
				"md5HashChunkSize",
				(IParseNode n) =>
				{
					Md5HashChunkSize = n.GetIntValue();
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
		writer.WriteStringValue("buildNumber", BuildNumber);
		writer.WriteStringValue("bundleId", BundleId);
		writer.WriteCollectionOfObjectValues<MacOSLobChildApp>("childApps", (IEnumerable<MacOSLobChildApp>)ChildApps);
		writer.WriteBoolValue("ignoreVersionDetection", IgnoreVersionDetection);
		writer.WriteBoolValue("installAsManaged", InstallAsManaged);
		writer.WriteCollectionOfPrimitiveValues<string>("md5Hash", (IEnumerable<string>)Md5Hash);
		writer.WriteIntValue("md5HashChunkSize", Md5HashChunkSize);
		writer.WriteObjectValue<MacOSMinimumOperatingSystem>("minimumSupportedOperatingSystem", MinimumSupportedOperatingSystem, Array.Empty<IParsable>());
		writer.WriteStringValue("versionNumber", VersionNumber);
	}
}
