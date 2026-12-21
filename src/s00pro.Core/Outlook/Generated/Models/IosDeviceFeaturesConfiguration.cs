using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// iOS Device Features Configuration Profile.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosDeviceFeaturesConfiguration : AppleDeviceFeaturesConfigurationBase, IParsable
{
	/// <summary>Asset tag information for the device, displayed on the login window and lock screen.</summary>
	public string? AssetTagTemplate { get; set; }

	/// <summary>A list of app and folders to appear on the Home Screen Dock. This collection can contain a maximum of 500 elements.</summary>
	public List<IosHomeScreenItem>? HomeScreenDockIcons { get; set; }

	/// <summary>A list of pages on the Home Screen. This collection can contain a maximum of 500 elements.</summary>
	public List<IosHomeScreenPage>? HomeScreenPages { get; set; }

	/// <summary>A footnote displayed on the login window and lock screen. Available in iOS 9.3.1 and later.</summary>
	public string? LockScreenFootnote { get; set; }

	/// <summary>Notification settings for each bundle id. Applicable to devices in supervised mode only (iOS 9.3 and later). This collection can contain a maximum of 500 elements.</summary>
	public List<IosNotificationSettings>? NotificationSettings { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosDeviceFeaturesConfiguration" /> and sets the default values.
	/// </summary>
	public IosDeviceFeaturesConfiguration()
	{
		OdataType = "#microsoft.graph.iosDeviceFeaturesConfiguration";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosDeviceFeaturesConfiguration" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosDeviceFeaturesConfiguration CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosDeviceFeaturesConfiguration();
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
				"assetTagTemplate",
				(IParseNode n) =>
				{
					AssetTagTemplate = n.GetStringValue();
				}
			},
			{
				"homeScreenDockIcons",
				(IParseNode n) =>
				{
					IEnumerable<IosHomeScreenItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosHomeScreenItem>((ParsableFactory<IosHomeScreenItem>)IosHomeScreenItem.CreateFromDiscriminatorValue);
					HomeScreenDockIcons = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosHomeScreenItem>(collectionOfObjectValues) : null);
				}
			},
			{
				"homeScreenPages",
				(IParseNode n) =>
				{
					IEnumerable<IosHomeScreenPage> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosHomeScreenPage>((ParsableFactory<IosHomeScreenPage>)IosHomeScreenPage.CreateFromDiscriminatorValue);
					HomeScreenPages = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosHomeScreenPage>(collectionOfObjectValues) : null);
				}
			},
			{
				"lockScreenFootnote",
				(IParseNode n) =>
				{
					LockScreenFootnote = n.GetStringValue();
				}
			},
			{
				"notificationSettings",
				(IParseNode n) =>
				{
					IEnumerable<IosNotificationSettings> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosNotificationSettings>((ParsableFactory<IosNotificationSettings>)IosNotificationSettings.CreateFromDiscriminatorValue);
					NotificationSettings = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosNotificationSettings>(collectionOfObjectValues) : null);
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
		writer.WriteStringValue("assetTagTemplate", AssetTagTemplate);
		writer.WriteCollectionOfObjectValues<IosHomeScreenItem>("homeScreenDockIcons", (IEnumerable<IosHomeScreenItem>)HomeScreenDockIcons);
		writer.WriteCollectionOfObjectValues<IosHomeScreenPage>("homeScreenPages", (IEnumerable<IosHomeScreenPage>)HomeScreenPages);
		writer.WriteStringValue("lockScreenFootnote", LockScreenFootnote);
		writer.WriteCollectionOfObjectValues<IosNotificationSettings>("notificationSettings", (IEnumerable<IosNotificationSettings>)NotificationSettings);
	}
}
