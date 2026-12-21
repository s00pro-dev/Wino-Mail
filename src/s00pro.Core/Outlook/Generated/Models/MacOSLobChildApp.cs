#nullable enable
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties of a macOS .app in the package
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSLobChildApp : IAdditionalDataHolder, IBackedModel, IParsable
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

	/// <summary>The build number of the app.</summary>
	public string? BuildNumber
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("buildNumber");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("buildNumber", value);
			}
		}
	}

	/// <summary>The bundleId of the app.</summary>
	public string? BundleId
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("bundleId");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("bundleId", value);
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

	/// <summary>The version number of the app.</summary>
	public string? VersionNumber
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<string>("versionNumber");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<string>("versionNumber", value);
			}
		}
	}

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSLobChildApp" /> and sets the default values.
	/// </summary>
	public MacOSLobChildApp()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSLobChildApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static MacOSLobChildApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSLobChildApp();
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
				"@odata.type",
				(IParseNode n) =>
				{
					OdataType = n.GetStringValue();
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
	public virtual void Serialize(ISerializationWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteStringValue("buildNumber", BuildNumber);
		writer.WriteStringValue("bundleId", BundleId);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteStringValue("versionNumber", VersionNumber);
		writer.WriteAdditionalData(AdditionalData);
	}
}
