#nullable enable
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// The minimum operating system required for a macOS app.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSMinimumOperatingSystem : IAdditionalDataHolder, IBackedModel, IParsable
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

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.10 or later is required to install the app. If 'False', OS X Version 10.10 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V1010
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_10");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_10", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.11 or later is required to install the app. If 'False', OS X Version 10.11 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V1011
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_11");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_11", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.12 or later is required to install the app. If 'False', OS X Version 10.12 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V1012
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_12");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_12", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.13 or later is required to install the app. If 'False', OS X Version 10.13 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V1013
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_13");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_13", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.14 or later is required to install the app. If 'False', OS X Version 10.14 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V1014
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_14");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_14", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.15 or later is required to install the app. If 'False', OS X Version 10.15 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V1015
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_15");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_15", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.7 or later is required to install the app. If 'False', OS X Version 10.7 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V107
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_7");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_7", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.8 or later is required to install the app. If 'False', OS X Version 10.8 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V108
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_8");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_8", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 10.9 or later is required to install the app. If 'False', OS X Version 10.9 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V109
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v10_9");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v10_9", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 11.0 or later is required to install the app. If 'False', OS X Version 11.0 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V110
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v11_0");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v11_0", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 12.0 or later is required to install the app. If 'False', OS X Version 12.0 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V120
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v12_0");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v12_0", value);
			}
		}
	}

	/// <summary>Indicates the minimum OS X version support required for the managed device. When 'True', macOS with OS X 13.0 or later is required to install the app. If 'False', OS X Version 13.0 is not the minimum version. Default value is False. Exactly one of the minimum operating system boolean values will be TRUE.</summary>
	public bool? V130
	{
		get
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore == null)
			{
				return null;
			}
			return backingStore.Get<bool?>("v13_0");
		}
		set
		{
			IBackingStore backingStore = BackingStore;
			if (backingStore != null)
			{
				backingStore.Set<bool?>("v13_0", value);
			}
		}
	}

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSMinimumOperatingSystem" /> and sets the default values.
	/// </summary>
	public MacOSMinimumOperatingSystem()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSMinimumOperatingSystem" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static MacOSMinimumOperatingSystem CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSMinimumOperatingSystem();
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
				"@odata.type",
				(IParseNode n) =>
				{
					OdataType = n.GetStringValue();
				}
			},
			{
				"v10_10",
				(IParseNode n) =>
				{
					V1010 = n.GetBoolValue();
				}
			},
			{
				"v10_11",
				(IParseNode n) =>
				{
					V1011 = n.GetBoolValue();
				}
			},
			{
				"v10_12",
				(IParseNode n) =>
				{
					V1012 = n.GetBoolValue();
				}
			},
			{
				"v10_13",
				(IParseNode n) =>
				{
					V1013 = n.GetBoolValue();
				}
			},
			{
				"v10_14",
				(IParseNode n) =>
				{
					V1014 = n.GetBoolValue();
				}
			},
			{
				"v10_15",
				(IParseNode n) =>
				{
					V1015 = n.GetBoolValue();
				}
			},
			{
				"v10_7",
				(IParseNode n) =>
				{
					V107 = n.GetBoolValue();
				}
			},
			{
				"v10_8",
				(IParseNode n) =>
				{
					V108 = n.GetBoolValue();
				}
			},
			{
				"v10_9",
				(IParseNode n) =>
				{
					V109 = n.GetBoolValue();
				}
			},
			{
				"v11_0",
				(IParseNode n) =>
				{
					V110 = n.GetBoolValue();
				}
			},
			{
				"v12_0",
				(IParseNode n) =>
				{
					V120 = n.GetBoolValue();
				}
			},
			{
				"v13_0",
				(IParseNode n) =>
				{
					V130 = n.GetBoolValue();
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
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteBoolValue("v10_10", V1010);
		writer.WriteBoolValue("v10_11", V1011);
		writer.WriteBoolValue("v10_12", V1012);
		writer.WriteBoolValue("v10_13", V1013);
		writer.WriteBoolValue("v10_14", V1014);
		writer.WriteBoolValue("v10_15", V1015);
		writer.WriteBoolValue("v10_7", V107);
		writer.WriteBoolValue("v10_8", V108);
		writer.WriteBoolValue("v10_9", V109);
		writer.WriteBoolValue("v11_0", V110);
		writer.WriteBoolValue("v12_0", V120);
		writer.WriteBoolValue("v13_0", V130);
		writer.WriteAdditionalData(AdditionalData);
	}
}
