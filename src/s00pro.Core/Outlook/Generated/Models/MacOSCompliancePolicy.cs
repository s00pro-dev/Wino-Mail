using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// This class contains compliance settings for Mac OS.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSCompliancePolicy : DeviceCompliancePolicy, IParsable
{
	/// <summary>Require that devices have enabled device threat protection.</summary>
	public bool? DeviceThreatProtectionEnabled { get; set; }

	/// <summary>Device threat protection levels for the Device Threat Protection API.</summary>
	public DeviceThreatProtectionLevel? DeviceThreatProtectionRequiredSecurityLevel { get; set; }

	/// <summary>Corresponds to the 'Block all incoming connections' option.</summary>
	public bool? FirewallBlockAllIncoming { get; set; }

	/// <summary>Whether the firewall should be enabled or not.</summary>
	public bool? FirewallEnabled { get; set; }

	/// <summary>Corresponds to 'Enable stealth mode.'</summary>
	public bool? FirewallEnableStealthMode { get; set; }

	/// <summary>Maximum MacOS version.</summary>
	public string? OsMaximumVersion { get; set; }

	/// <summary>Minimum MacOS version.</summary>
	public string? OsMinimumVersion { get; set; }

	/// <summary>Indicates whether or not to block simple passwords.</summary>
	public bool? PasswordBlockSimple { get; set; }

	/// <summary>Number of days before the password expires. Valid values 1 to 65535</summary>
	public int? PasswordExpirationDays { get; set; }

	/// <summary>The number of character sets required in the password.</summary>
	public int? PasswordMinimumCharacterSetCount { get; set; }

	/// <summary>Minimum length of password. Valid values 4 to 14</summary>
	public int? PasswordMinimumLength { get; set; }

	/// <summary>Minutes of inactivity before a password is required.</summary>
	public int? PasswordMinutesOfInactivityBeforeLock { get; set; }

	/// <summary>Number of previous passwords to block. Valid values 1 to 24</summary>
	public int? PasswordPreviousPasswordBlockCount { get; set; }

	/// <summary>Whether or not to require a password.</summary>
	public bool? PasswordRequired { get; set; }

	/// <summary>Possible values of required passwords.</summary>
	public RequiredPasswordType? PasswordRequiredType { get; set; }

	/// <summary>Require encryption on Mac OS devices.</summary>
	public bool? StorageRequireEncryption { get; set; }

	/// <summary>Require that devices have enabled system integrity protection.</summary>
	public bool? SystemIntegrityProtectionEnabled { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSCompliancePolicy" /> and sets the default values.
	/// </summary>
	public MacOSCompliancePolicy()
	{
		OdataType = "#microsoft.graph.macOSCompliancePolicy";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSCompliancePolicy" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static MacOSCompliancePolicy CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSCompliancePolicy();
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
				"deviceThreatProtectionEnabled",
				(IParseNode n) =>
				{
					DeviceThreatProtectionEnabled = n.GetBoolValue();
				}
			},
			{
				"deviceThreatProtectionRequiredSecurityLevel",
				(IParseNode n) =>
				{
					DeviceThreatProtectionRequiredSecurityLevel = n.GetEnumValue<DeviceThreatProtectionLevel>();
				}
			},
			{
				"firewallBlockAllIncoming",
				(IParseNode n) =>
				{
					FirewallBlockAllIncoming = n.GetBoolValue();
				}
			},
			{
				"firewallEnableStealthMode",
				(IParseNode n) =>
				{
					FirewallEnableStealthMode = n.GetBoolValue();
				}
			},
			{
				"firewallEnabled",
				(IParseNode n) =>
				{
					FirewallEnabled = n.GetBoolValue();
				}
			},
			{
				"osMaximumVersion",
				(IParseNode n) =>
				{
					OsMaximumVersion = n.GetStringValue();
				}
			},
			{
				"osMinimumVersion",
				(IParseNode n) =>
				{
					OsMinimumVersion = n.GetStringValue();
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
			},
			{
				"storageRequireEncryption",
				(IParseNode n) =>
				{
					StorageRequireEncryption = n.GetBoolValue();
				}
			},
			{
				"systemIntegrityProtectionEnabled",
				(IParseNode n) =>
				{
					SystemIntegrityProtectionEnabled = n.GetBoolValue();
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
		writer.WriteBoolValue("deviceThreatProtectionEnabled", DeviceThreatProtectionEnabled);
		writer.WriteEnumValue<DeviceThreatProtectionLevel>("deviceThreatProtectionRequiredSecurityLevel", DeviceThreatProtectionRequiredSecurityLevel);
		writer.WriteBoolValue("firewallBlockAllIncoming", FirewallBlockAllIncoming);
		writer.WriteBoolValue("firewallEnabled", FirewallEnabled);
		writer.WriteBoolValue("firewallEnableStealthMode", FirewallEnableStealthMode);
		writer.WriteStringValue("osMaximumVersion", OsMaximumVersion);
		writer.WriteStringValue("osMinimumVersion", OsMinimumVersion);
		writer.WriteBoolValue("passwordBlockSimple", PasswordBlockSimple);
		writer.WriteIntValue("passwordExpirationDays", PasswordExpirationDays);
		writer.WriteIntValue("passwordMinimumCharacterSetCount", PasswordMinimumCharacterSetCount);
		writer.WriteIntValue("passwordMinimumLength", PasswordMinimumLength);
		writer.WriteIntValue("passwordMinutesOfInactivityBeforeLock", PasswordMinutesOfInactivityBeforeLock);
		writer.WriteIntValue("passwordPreviousPasswordBlockCount", PasswordPreviousPasswordBlockCount);
		writer.WriteBoolValue("passwordRequired", PasswordRequired);
		writer.WriteEnumValue<RequiredPasswordType>("passwordRequiredType", PasswordRequiredType);
		writer.WriteBoolValue("storageRequireEncryption", StorageRequireEncryption);
		writer.WriteBoolValue("systemIntegrityProtectionEnabled", SystemIntegrityProtectionEnabled);
	}
}
