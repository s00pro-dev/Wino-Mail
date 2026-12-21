using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// This class contains compliance settings for IOS.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosCompliancePolicy : DeviceCompliancePolicy, IParsable
{
	/// <summary>Require that devices have enabled device threat protection .</summary>
	public bool? DeviceThreatProtectionEnabled { get; set; }

	/// <summary>Device threat protection levels for the Device Threat Protection API.</summary>
	public DeviceThreatProtectionLevel? DeviceThreatProtectionRequiredSecurityLevel { get; set; }

	/// <summary>Indicates whether or not to require a managed email profile.</summary>
	public bool? ManagedEmailProfileRequired { get; set; }

	/// <summary>Maximum IOS version.</summary>
	public string? OsMaximumVersion { get; set; }

	/// <summary>Minimum IOS version.</summary>
	public string? OsMinimumVersion { get; set; }

	/// <summary>Indicates whether or not to block simple passcodes.</summary>
	public bool? PasscodeBlockSimple { get; set; }

	/// <summary>Number of days before the passcode expires. Valid values 1 to 65535</summary>
	public int? PasscodeExpirationDays { get; set; }

	/// <summary>The number of character sets required in the password.</summary>
	public int? PasscodeMinimumCharacterSetCount { get; set; }

	/// <summary>Minimum length of passcode. Valid values 4 to 14</summary>
	public int? PasscodeMinimumLength { get; set; }

	/// <summary>Minutes of inactivity before a passcode is required.</summary>
	public int? PasscodeMinutesOfInactivityBeforeLock { get; set; }

	/// <summary>Number of previous passcodes to block. Valid values 1 to 24</summary>
	public int? PasscodePreviousPasscodeBlockCount { get; set; }

	/// <summary>Indicates whether or not to require a passcode.</summary>
	public bool? PasscodeRequired { get; set; }

	/// <summary>Possible values of required passwords.</summary>
	public RequiredPasswordType? PasscodeRequiredType { get; set; }

	/// <summary>Indicates the device should not be jailbroken. When TRUE, if the device is detected as jailbroken it will be reported non-compliant. When FALSE, the device is not reported as non-compliant regardless of device jailbroken state. Default is FALSE.</summary>
	public bool? SecurityBlockJailbrokenDevices { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosCompliancePolicy" /> and sets the default values.
	/// </summary>
	public IosCompliancePolicy()
	{
		OdataType = "#microsoft.graph.iosCompliancePolicy";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosCompliancePolicy" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosCompliancePolicy CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosCompliancePolicy();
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
				"managedEmailProfileRequired",
				(IParseNode n) =>
				{
					ManagedEmailProfileRequired = n.GetBoolValue();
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
				"passcodeBlockSimple",
				(IParseNode n) =>
				{
					PasscodeBlockSimple = n.GetBoolValue();
				}
			},
			{
				"passcodeExpirationDays",
				(IParseNode n) =>
				{
					PasscodeExpirationDays = n.GetIntValue();
				}
			},
			{
				"passcodeMinimumCharacterSetCount",
				(IParseNode n) =>
				{
					PasscodeMinimumCharacterSetCount = n.GetIntValue();
				}
			},
			{
				"passcodeMinimumLength",
				(IParseNode n) =>
				{
					PasscodeMinimumLength = n.GetIntValue();
				}
			},
			{
				"passcodeMinutesOfInactivityBeforeLock",
				(IParseNode n) =>
				{
					PasscodeMinutesOfInactivityBeforeLock = n.GetIntValue();
				}
			},
			{
				"passcodePreviousPasscodeBlockCount",
				(IParseNode n) =>
				{
					PasscodePreviousPasscodeBlockCount = n.GetIntValue();
				}
			},
			{
				"passcodeRequired",
				(IParseNode n) =>
				{
					PasscodeRequired = n.GetBoolValue();
				}
			},
			{
				"passcodeRequiredType",
				(IParseNode n) =>
				{
					PasscodeRequiredType = n.GetEnumValue<RequiredPasswordType>();
				}
			},
			{
				"securityBlockJailbrokenDevices",
				(IParseNode n) =>
				{
					SecurityBlockJailbrokenDevices = n.GetBoolValue();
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
		writer.WriteBoolValue("managedEmailProfileRequired", ManagedEmailProfileRequired);
		writer.WriteStringValue("osMaximumVersion", OsMaximumVersion);
		writer.WriteStringValue("osMinimumVersion", OsMinimumVersion);
		writer.WriteBoolValue("passcodeBlockSimple", PasscodeBlockSimple);
		writer.WriteIntValue("passcodeExpirationDays", PasscodeExpirationDays);
		writer.WriteIntValue("passcodeMinimumCharacterSetCount", PasscodeMinimumCharacterSetCount);
		writer.WriteIntValue("passcodeMinimumLength", PasscodeMinimumLength);
		writer.WriteIntValue("passcodeMinutesOfInactivityBeforeLock", PasscodeMinutesOfInactivityBeforeLock);
		writer.WriteIntValue("passcodePreviousPasscodeBlockCount", PasscodePreviousPasscodeBlockCount);
		writer.WriteBoolValue("passcodeRequired", PasscodeRequired);
		writer.WriteEnumValue<RequiredPasswordType>("passcodeRequiredType", PasscodeRequiredType);
		writer.WriteBoolValue("securityBlockJailbrokenDevices", SecurityBlockJailbrokenDevices);
	}
}
