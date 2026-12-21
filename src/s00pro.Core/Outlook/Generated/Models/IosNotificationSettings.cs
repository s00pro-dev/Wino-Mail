#nullable enable
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// An item describing notification setting.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosNotificationSettings : IAdditionalDataHolder, IBackedModel, IParsable
{
	/// <summary>Stores additional data not described in the OpenAPI description found when deserializing. Can be used for serialization as well.</summary>
	public IDictionary<string, object> AdditionalData
	{
		get
		{
			return BackingStore.Get<IDictionary<string, object>>("AdditionalData") ?? new Dictionary<string, object>();
		}
		set
		{
			BackingStore.Set<IDictionary<string, object>>("AdditionalData", value);
		}
	}

	/// <summary>Notification Settings Alert Type.</summary>
	public IosNotificationAlertType? AlertType
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<IosNotificationAlertType?>("alertType");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<IosNotificationAlertType?>("alertType", value);
			}
		}
	}

	/// <summary>Application name to be associated with the bundleID.</summary>
	public string? AppName
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("appName");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("appName", value);
			}
		}
	}

	/// <summary>Stores model information.</summary>
	public IBackingStore BackingStore { get; private set; }

	/// <summary>Indicates whether badges are allowed for this app.</summary>
	public bool? BadgesEnabled
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("badgesEnabled");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("badgesEnabled", value);
			}
		}
	}

	/// <summary>Bundle id of app to which to apply these notification settings.</summary>
	public string? BundleID
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("bundleID");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("bundleID", value);
			}
		}
	}

	/// <summary>Indicates whether notifications are allowed for this app.</summary>
	public bool? Enabled
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("enabled");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("enabled", value);
			}
		}
	}

	/// <summary>The OdataType property</summary>
	public string? OdataType
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("@odata.type");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("@odata.type", value);
			}
		}
	}

	/// <summary>Publisher to be associated with the bundleID.</summary>
	public string? Publisher
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("publisher");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("publisher", value);
			}
		}
	}

	/// <summary>Indicates whether notifications can be shown in notification center.</summary>
	public bool? ShowInNotificationCenter
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("showInNotificationCenter");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("showInNotificationCenter", value);
			}
		}
	}

	/// <summary>Indicates whether notifications can be shown on the lock screen.</summary>
	public bool? ShowOnLockScreen
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("showOnLockScreen");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("showOnLockScreen", value);
			}
		}
	}

	/// <summary>Indicates whether sounds are allowed for this app.</summary>
	public bool? SoundsEnabled
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("soundsEnabled");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("soundsEnabled", value);
			}
		}
	}

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosNotificationSettings" /> and sets the default values.
	/// </summary>
	public IosNotificationSettings()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosNotificationSettings" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static IosNotificationSettings CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosNotificationSettings();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public virtual IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>
		{
			{
				"alertType",
				(IParseNode n) =>
				{
					AlertType = n.GetEnumValue<IosNotificationAlertType>();
				}
			},
			{
				"appName",
				(IParseNode n) =>
				{
					AppName = n.GetStringValue();
				}
			},
			{
				"badgesEnabled",
				(IParseNode n) =>
				{
					BadgesEnabled = n.GetBoolValue();
				}
			},
			{
				"bundleID",
				(IParseNode n) =>
				{
					BundleID = n.GetStringValue();
				}
			},
			{
				"enabled",
				(IParseNode n) =>
				{
					Enabled = n.GetBoolValue();
				}
			},
			{
				"@odata.type",
				(IParseNode n) =>
				{
					OdataType = n.GetStringValue();
				}
			},
			{
				"publisher",
				(IParseNode n) =>
				{
					Publisher = n.GetStringValue();
				}
			},
			{
				"showInNotificationCenter",
				(IParseNode n) =>
				{
					ShowInNotificationCenter = n.GetBoolValue();
				}
			},
			{
				"showOnLockScreen",
				(IParseNode n) =>
				{
					ShowOnLockScreen = n.GetBoolValue();
				}
			},
			{
				"soundsEnabled",
				(IParseNode n) =>
				{
					SoundsEnabled = n.GetBoolValue();
				}
			}
		};
	}

	/// <summary>
	/// Serializes information the current object
	/// </summary>
	/// <param name="writer">Serialization writer to use to serialize this model</param>
	public virtual void Serialize(ISerializationWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteEnumValue<IosNotificationAlertType>("alertType", AlertType);
		writer.WriteStringValue("appName", AppName);
		writer.WriteBoolValue("badgesEnabled", BadgesEnabled);
		writer.WriteStringValue("bundleID", BundleID);
		writer.WriteBoolValue("enabled", Enabled);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteStringValue("publisher", Publisher);
		writer.WriteBoolValue("showInNotificationCenter", ShowInNotificationCenter);
		writer.WriteBoolValue("showOnLockScreen", ShowOnLockScreen);
		writer.WriteBoolValue("soundsEnabled", SoundsEnabled);
		writer.WriteAdditionalData(AdditionalData);
	}
}
