#nullable enable
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// A page containing apps, folders, and web clips on the Home Screen.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosHomeScreenPage : IAdditionalDataHolder, IBackedModel, IParsable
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

	/// <summary>Name of the page</summary>
	public string? DisplayName
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("displayName");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("displayName", value);
			}
		}
	}

	/// <summary>A list of apps, folders, and web clips to appear on a page. This collection can contain a maximum of 500 elements.</summary>
	public List<IosHomeScreenItem>? Icons
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<List<IosHomeScreenItem>>("icons");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<List<IosHomeScreenItem>>("icons", value);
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
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosHomeScreenPage" /> and sets the default values.
	/// </summary>
	public IosHomeScreenPage()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosHomeScreenPage" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static IosHomeScreenPage CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosHomeScreenPage();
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
				"displayName",
				(IParseNode n) =>
				{
					DisplayName = n.GetStringValue();
				}
			},
			{
				"icons",
				(IParseNode n) =>
				{
					IEnumerable<IosHomeScreenItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosHomeScreenItem>((ParsableFactory<IosHomeScreenItem>)IosHomeScreenItem.CreateFromDiscriminatorValue);
					Icons = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosHomeScreenItem>(collectionOfObjectValues) : null);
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
		writer.WriteStringValue("displayName", DisplayName);
		writer.WriteCollectionOfObjectValues<IosHomeScreenItem>("icons", (IEnumerable<IosHomeScreenItem>)Icons!);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteAdditionalData(AdditionalData);
	}
}
