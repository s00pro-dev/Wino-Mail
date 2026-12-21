#nullable enable
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// Network Usage Rules allow enterprises to specify how managed apps use networks, such as cellular data networks.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosNetworkUsageRule : IAdditionalDataHolder, IBackedModel, IParsable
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

	/// <summary>Stores model information.</summary>
	public IBackingStore BackingStore { get; private set; }

	/// <summary>If set to true, corresponding managed apps will not be allowed to use cellular data at any time.</summary>
	public bool? CellularDataBlocked
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("cellularDataBlocked");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("cellularDataBlocked", value);
			}
		}
	}

	/// <summary>If set to true, corresponding managed apps will not be allowed to use cellular data when roaming.</summary>
	public bool? CellularDataBlockWhenRoaming
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("cellularDataBlockWhenRoaming");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("cellularDataBlockWhenRoaming", value);
			}
		}
	}

	/// <summary>Information about the managed apps that this rule is going to apply to. This collection can contain a maximum of 500 elements.</summary>
	public List<AppListItem>? ManagedApps
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<List<AppListItem>>("managedApps");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<List<AppListItem>>("managedApps", value);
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

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosNetworkUsageRule" /> and sets the default values.
	/// </summary>
	public IosNetworkUsageRule()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosNetworkUsageRule" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static IosNetworkUsageRule CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosNetworkUsageRule();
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
				"cellularDataBlockWhenRoaming",
				(IParseNode n) =>
				{
					CellularDataBlockWhenRoaming = n.GetBoolValue();
				}
			},
			{
				"cellularDataBlocked",
				(IParseNode n) =>
				{
					CellularDataBlocked = n.GetBoolValue();
				}
			},
			{
				"managedApps",
				(IParseNode n) =>
				{
					IEnumerable<AppListItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<AppListItem>((ParsableFactory<AppListItem>)AppListItem.CreateFromDiscriminatorValue);
					ManagedApps = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<AppListItem>(collectionOfObjectValues) : null);
				}
			},
			{
				"@odata.type",
				(IParseNode n) =>
				{
					OdataType = n.GetStringValue();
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
		writer.WriteBoolValue("cellularDataBlocked", CellularDataBlocked);
		writer.WriteBoolValue("cellularDataBlockWhenRoaming", CellularDataBlockWhenRoaming);
		writer.WriteCollectionOfObjectValues<AppListItem>("managedApps", (IEnumerable<AppListItem>)ManagedApps!);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteAdditionalData(AdditionalData);
	}
}
