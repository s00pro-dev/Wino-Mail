using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// IOS Update Configuration, allows you to configure time window within week to install iOS updates
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosUpdateConfiguration : DeviceConfiguration, IParsable
{
	/// <summary>Active Hours End (active hours mean the time window when updates install should not happen)</summary>
	public Microsoft.Kiota.Abstractions.Time? ActiveHoursEnd { get; set; }

	/// <summary>Active Hours Start (active hours mean the time window when updates install should not happen)</summary>
	public Microsoft.Kiota.Abstractions.Time? ActiveHoursStart { get; set; }

	/// <summary>Days in week for which active hours are configured. This collection can contain a maximum of 7 elements.</summary>
	public List<DayOfWeekObject?>? ScheduledInstallDays { get; set; }

	/// <summary>UTC Time Offset indicated in minutes</summary>
	public int? UtcTimeOffsetInMinutes { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosUpdateConfiguration" /> and sets the default values.
	/// </summary>
	public IosUpdateConfiguration()
	{
		OdataType = "#microsoft.graph.iosUpdateConfiguration";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosUpdateConfiguration" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosUpdateConfiguration CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosUpdateConfiguration();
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
				"activeHoursEnd",
				(IParseNode n) =>
				{
					ActiveHoursEnd = n.GetTimeValue();
				}
			},
			{
				"activeHoursStart",
				(IParseNode n) =>
				{
					ActiveHoursStart = n.GetTimeValue();
				}
			},
			{
				"scheduledInstallDays",
				(IParseNode n) =>
				{
					IEnumerable<DayOfWeekObject?> collectionOfEnumValues = n.GetCollectionOfEnumValues<DayOfWeekObject>();
					ScheduledInstallDays = ((collectionOfEnumValues != null) ? IEnumerableExtensions.AsList<DayOfWeekObject?>(collectionOfEnumValues) : null);
				}
			},
			{
				"utcTimeOffsetInMinutes",
				(IParseNode n) =>
				{
					UtcTimeOffsetInMinutes = n.GetIntValue();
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
		writer.WriteTimeValue("activeHoursEnd", ActiveHoursEnd);
		writer.WriteTimeValue("activeHoursStart", ActiveHoursStart);
		writer.WriteCollectionOfEnumValues<DayOfWeekObject>("scheduledInstallDays", (IEnumerable<DayOfWeekObject?>)ScheduledInstallDays);
		writer.WriteIntValue("utcTimeOffsetInMinutes", UtcTimeOffsetInMinutes);
	}
}
