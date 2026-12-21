using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// This topic provides descriptions of the declared methods, properties and relationships exposed by the macOSGeneralDeviceConfiguration resource.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSGeneralDeviceConfiguration : DeviceConfiguration, IParsable
{
	/// <summary>Possible values of the compliance app list.</summary>
	public AppListType? CompliantAppListType { get; set; }

	/// <summary>List of apps in the compliance (either allow list or block list, controlled by CompliantAppListType). This collection can contain a maximum of 10000 elements.</summary>
	public List<AppListItem>? CompliantAppsList { get; set; }

	/// <summary>An email address lacking a suffix that matches any of these strings will be considered out-of-domain.</summary>
	public List<string>? EmailInDomainSuffixes { get; set; }

	/// <summary>Block simple passwords.</summary>
	public bool? PasswordBlockSimple { get; set; }

	/// <summary>Number of days before the password expires.</summary>
	public int? PasswordExpirationDays { get; set; }

	/// <summary>Number of character sets a password must contain. Valid values 0 to 4</summary>
	public int? PasswordMinimumCharacterSetCount { get; set; }

	/// <summary>Minimum length of passwords.</summary>
	public int? PasswordMinimumLength { get; set; }

	/// <summary>Minutes of inactivity required before a password is required.</summary>
	public int? PasswordMinutesOfInactivityBeforeLock { get; set; }

	/// <summary>Minutes of inactivity required before the screen times out.</summary>
	public int? PasswordMinutesOfInactivityBeforeScreenTimeout { get; set; }

	/// <summary>Number of previous passwords to block.</summary>
	public int? PasswordPreviousPasswordBlockCount { get; set; }

	/// <summary>Whether or not to require a password.</summary>
	public bool? PasswordRequired { get; set; }

	/// <summary>Possible values of required passwords.</summary>
	public RequiredPasswordType? PasswordRequiredType { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSGeneralDeviceConfiguration" /> and sets the default values.
	/// </summary>
	public MacOSGeneralDeviceConfiguration()
	{
		OdataType = "#microsoft.graph.macOSGeneralDeviceConfiguration";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSGeneralDeviceConfiguration" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOSGeneralDeviceConfiguration CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSGeneralDeviceConfiguration();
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
				"compliantAppListType",
				(IParseNode n) =>
				{
					CompliantAppListType = n.GetEnumValue<AppListType>();
				}
			},
			{
				"compliantAppsList",
				(IParseNode n) =>
				{
					IEnumerable<AppListItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<AppListItem>((ParsableFactory<AppListItem>)AppListItem.CreateFromDiscriminatorValue);
					CompliantAppsList = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<AppListItem>(collectionOfObjectValues) : null);
				}
			},
			{
				"emailInDomainSuffixes",
				(IParseNode n) =>
				{
					IEnumerable<string> collectionOfPrimitiveValues = n.GetCollectionOfPrimitiveValues<string>();
					EmailInDomainSuffixes = ((collectionOfPrimitiveValues != null) ? IEnumerableExtensions.AsList<string>(collectionOfPrimitiveValues) : null);
				}
			},
			{
				"passwordBlockSimple",
				(IParseNode n) =>
				{
					PasswordBlockSimple = n.GetBoolValue();
				}
			},
			{
				"passwordExpirationDays",
				(IParseNode n) =>
				{
					PasswordExpirationDays = n.GetIntValue();
				}
			},
			{
				"passwordMinimumCharacterSetCount",
				(IParseNode n) =>
				{
					PasswordMinimumCharacterSetCount = n.GetIntValue();
				}
			},
			{
				"passwordMinimumLength",
				(IParseNode n) =>
				{
					PasswordMinimumLength = n.GetIntValue();
				}
			},
			{
				"passwordMinutesOfInactivityBeforeLock",
				(IParseNode n) =>
				{
					PasswordMinutesOfInactivityBeforeLock = n.GetIntValue();
				}
			},
			{
				"passwordMinutesOfInactivityBeforeScreenTimeout",
				(IParseNode n) =>
				{
					PasswordMinutesOfInactivityBeforeScreenTimeout = n.GetIntValue();
				}
			},
			{
				"passwordPreviousPasswordBlockCount",
				(IParseNode n) =>
				{
					PasswordPreviousPasswordBlockCount = n.GetIntValue();
				}
			},
			{
				"passwordRequired",
				(IParseNode n) =>
				{
					PasswordRequired = n.GetBoolValue();
				}
			},
			{
				"passwordRequiredType",
				(IParseNode n) =>
				{
					PasswordRequiredType = n.GetEnumValue<RequiredPasswordType>();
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
		writer.WriteEnumValue<AppListType>("compliantAppListType", CompliantAppListType);
		writer.WriteCollectionOfObjectValues<AppListItem>("compliantAppsList", (IEnumerable<AppListItem>)CompliantAppsList);
		writer.WriteCollectionOfPrimitiveValues<string>("emailInDomainSuffixes", (IEnumerable<string>)EmailInDomainSuffixes);
		writer.WriteBoolValue("passwordBlockSimple", PasswordBlockSimple);
		writer.WriteIntValue("passwordExpirationDays", PasswordExpirationDays);
		writer.WriteIntValue("passwordMinimumCharacterSetCount", PasswordMinimumCharacterSetCount);
		writer.WriteIntValue("passwordMinimumLength", PasswordMinimumLength);
		writer.WriteIntValue("passwordMinutesOfInactivityBeforeLock", PasswordMinutesOfInactivityBeforeLock);
		writer.WriteIntValue("passwordMinutesOfInactivityBeforeScreenTimeout", PasswordMinutesOfInactivityBeforeScreenTimeout);
		writer.WriteIntValue("passwordPreviousPasswordBlockCount", PasswordPreviousPasswordBlockCount);
		writer.WriteBoolValue("passwordRequired", PasswordRequired);
		writer.WriteEnumValue<RequiredPasswordType>("passwordRequiredType", PasswordRequiredType);
	}
}
