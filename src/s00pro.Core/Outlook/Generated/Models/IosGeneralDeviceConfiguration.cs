using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// This topic provides descriptions of the declared methods, properties and relationships exposed by the iosGeneralDeviceConfiguration resource.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosGeneralDeviceConfiguration : DeviceConfiguration, IParsable
{
	/// <summary>Indicates whether or not to allow account modification when the device is in supervised mode.</summary>
	public bool? AccountBlockModification { get; set; }

	/// <summary>Indicates whether or not to allow activation lock when the device is in the supervised mode.</summary>
	public bool? ActivationLockAllowWhenSupervised { get; set; }

	/// <summary>Indicates whether or not to allow AirDrop when the device is in supervised mode.</summary>
	public bool? AirDropBlocked { get; set; }

	/// <summary>Indicates whether or not to cause AirDrop to be considered an unmanaged drop target (iOS 9.0 and later).</summary>
	public bool? AirDropForceUnmanagedDropTarget { get; set; }

	/// <summary>Indicates whether or not to enforce all devices receiving AirPlay requests from this device to use a pairing password.</summary>
	public bool? AirPlayForcePairingPasswordForOutgoingRequests { get; set; }

	/// <summary>Indicates whether or not to block the user from using News when the device is in supervised mode (iOS 9.0 and later).</summary>
	public bool? AppleNewsBlocked { get; set; }

	/// <summary>Indicates whether or not to allow Apple Watch pairing when the device is in supervised mode (iOS 9.0 and later).</summary>
	public bool? AppleWatchBlockPairing { get; set; }

	/// <summary>Indicates whether or not to force a paired Apple Watch to use Wrist Detection (iOS 8.2 and later).</summary>
	public bool? AppleWatchForceWristDetection { get; set; }

	/// <summary>Gets or sets the list of iOS apps allowed to autonomously enter Single App Mode. Supervised only. iOS 7.0 and later. This collection can contain a maximum of 500 elements.</summary>
	public List<AppListItem>? AppsSingleAppModeList { get; set; }

	/// <summary>Indicates whether or not to block the automatic downloading of apps purchased on other devices when the device is in supervised mode (iOS 9.0 and later).</summary>
	public bool? AppStoreBlockAutomaticDownloads { get; set; }

	/// <summary>Indicates whether or not to block the user from using the App Store. Requires a supervised device for iOS 13 and later.</summary>
	public bool? AppStoreBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from making in app purchases.</summary>
	public bool? AppStoreBlockInAppPurchases { get; set; }

	/// <summary>Indicates whether or not to block the App Store app, not restricting installation through Host apps. Applies to supervised mode only (iOS 9.0 and later).</summary>
	public bool? AppStoreBlockUIAppInstallation { get; set; }

	/// <summary>Indicates whether or not to require a password when using the app store.</summary>
	public bool? AppStoreRequirePassword { get; set; }

	/// <summary>List of apps in the visibility list (either visible/launchable apps list or hidden/unlaunchable apps list, controlled by AppsVisibilityListType) (iOS 9.3 and later). This collection can contain a maximum of 10000 elements.</summary>
	public List<AppListItem>? AppsVisibilityList { get; set; }

	/// <summary>Possible values of the compliance app list.</summary>
	public AppListType? AppsVisibilityListType { get; set; }

	/// <summary>Indicates whether or not to allow modification of Bluetooth settings when the device is in supervised mode (iOS 10.0 and later).</summary>
	public bool? BluetoothBlockModification { get; set; }

	/// <summary>Indicates whether or not to block the user from accessing the camera of the device. Requires a supervised device for iOS 13 and later.</summary>
	public bool? CameraBlocked { get; set; }

	/// <summary>Indicates whether or not to block data roaming.</summary>
	public bool? CellularBlockDataRoaming { get; set; }

	/// <summary>Indicates whether or not to block global background fetch while roaming.</summary>
	public bool? CellularBlockGlobalBackgroundFetchWhileRoaming { get; set; }

	/// <summary>Indicates whether or not to allow changes to cellular app data usage settings when the device is in supervised mode.</summary>
	public bool? CellularBlockPerAppDataModification { get; set; }

	/// <summary>Indicates whether or not to block Personal Hotspot.</summary>
	public bool? CellularBlockPersonalHotspot { get; set; }

	/// <summary>Indicates whether or not to block voice roaming.</summary>
	public bool? CellularBlockVoiceRoaming { get; set; }

	/// <summary>Indicates whether or not to block untrusted TLS certificates.</summary>
	public bool? CertificatesBlockUntrustedTlsCertificates { get; set; }

	/// <summary>Indicates whether or not to allow remote screen observation by Classroom app when the device is in supervised mode (iOS 9.3 and later).</summary>
	public bool? ClassroomAppBlockRemoteScreenObservation { get; set; }

	/// <summary>Indicates whether or not to automatically give permission to the teacher of a managed course on the Classroom app to view a student's screen without prompting when the device is in supervised mode.</summary>
	public bool? ClassroomAppForceUnpromptedScreenObservation { get; set; }

	/// <summary>Possible values of the compliance app list.</summary>
	public AppListType? CompliantAppListType { get; set; }

	/// <summary>List of apps in the compliance (either allow list or block list, controlled by CompliantAppListType). This collection can contain a maximum of 10000 elements.</summary>
	public List<AppListItem>? CompliantAppsList { get; set; }

	/// <summary>Indicates whether or not to block the user from installing configuration profiles and certificates interactively when the device is in supervised mode.</summary>
	public bool? ConfigurationProfileBlockChanges { get; set; }

	/// <summary>Indicates whether or not to block definition lookup when the device is in supervised mode (iOS 8.1.3 and later ).</summary>
	public bool? DefinitionLookupBlocked { get; set; }

	/// <summary>Indicates whether or not to allow the user to enables restrictions in the device settings when the device is in supervised mode.</summary>
	public bool? DeviceBlockEnableRestrictions { get; set; }

	/// <summary>Indicates whether or not to allow the use of the 'Erase all content and settings' option on the device when the device is in supervised mode.</summary>
	public bool? DeviceBlockEraseContentAndSettings { get; set; }

	/// <summary>Indicates whether or not to allow device name modification when the device is in supervised mode (iOS 9.0 and later).</summary>
	public bool? DeviceBlockNameModification { get; set; }

	/// <summary>Indicates whether or not to block diagnostic data submission.</summary>
	public bool? DiagnosticDataBlockSubmission { get; set; }

	/// <summary>Indicates whether or not to allow diagnostics submission settings modification when the device is in supervised mode (iOS 9.3.2 and later).</summary>
	public bool? DiagnosticDataBlockSubmissionModification { get; set; }

	/// <summary>Indicates whether or not to block the user from viewing managed documents in unmanaged apps.</summary>
	public bool? DocumentsBlockManagedDocumentsInUnmanagedApps { get; set; }

	/// <summary>Indicates whether or not to block the user from viewing unmanaged documents in managed apps.</summary>
	public bool? DocumentsBlockUnmanagedDocumentsInManagedApps { get; set; }

	/// <summary>An email address lacking a suffix that matches any of these strings will be considered out-of-domain.</summary>
	public List<string>? EmailInDomainSuffixes { get; set; }

	/// <summary>Indicates whether or not to block the user from trusting an enterprise app.</summary>
	public bool? EnterpriseAppBlockTrust { get; set; }

	/// <summary>[Deprecated] Configuring this setting and setting the value to 'true' has no effect on the device.</summary>
	public bool? EnterpriseAppBlockTrustModification { get; set; }

	/// <summary>Indicates whether or not to block the user from using FaceTime. Requires a supervised device for iOS 13 and later.</summary>
	public bool? FaceTimeBlocked { get; set; }

	/// <summary>Indicates whether or not to block changes to Find My Friends when the device is in supervised mode.</summary>
	public bool? FindMyFriendsBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from using Game Center when the device is in supervised mode.</summary>
	public bool? GameCenterBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from having friends in Game Center. Requires a supervised device for iOS 13 and later.</summary>
	public bool? GamingBlockGameCenterFriends { get; set; }

	/// <summary>Indicates whether or not to block the user from using multiplayer gaming. Requires a supervised device for iOS 13 and later.</summary>
	public bool? GamingBlockMultiplayer { get; set; }

	/// <summary>indicates whether or not to allow host pairing to control the devices an iOS device can pair with when the iOS device is in supervised mode.</summary>
	public bool? HostPairingBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from using the iBooks Store when the device is in supervised mode.</summary>
	public bool? IBooksStoreBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from downloading media from the iBookstore that has been tagged as erotica.</summary>
	public bool? IBooksStoreBlockErotica { get; set; }

	/// <summary>Indicates whether or not to block the user from continuing work they started on iOS device to another iOS or macOS device.</summary>
	public bool? ICloudBlockActivityContinuation { get; set; }

	/// <summary>Indicates whether or not to block iCloud backup. Requires a supervised device for iOS 13 and later.</summary>
	public bool? ICloudBlockBackup { get; set; }

	/// <summary>Indicates whether or not to block iCloud document sync. Requires a supervised device for iOS 13 and later.</summary>
	public bool? ICloudBlockDocumentSync { get; set; }

	/// <summary>Indicates whether or not to block Managed Apps Cloud Sync.</summary>
	public bool? ICloudBlockManagedAppsSync { get; set; }

	/// <summary>Indicates whether or not to block iCloud Photo Library.</summary>
	public bool? ICloudBlockPhotoLibrary { get; set; }

	/// <summary>Indicates whether or not to block iCloud Photo Stream Sync.</summary>
	public bool? ICloudBlockPhotoStreamSync { get; set; }

	/// <summary>Indicates whether or not to block Shared Photo Stream.</summary>
	public bool? ICloudBlockSharedPhotoStream { get; set; }

	/// <summary>Indicates whether or not to require backups to iCloud be encrypted.</summary>
	public bool? ICloudRequireEncryptedBackup { get; set; }

	/// <summary>Indicates whether or not to block the user from accessing explicit content in iTunes and the App Store. Requires a supervised device for iOS 13 and later.</summary>
	public bool? ITunesBlockExplicitContent { get; set; }

	/// <summary>Indicates whether or not to block Music service and revert Music app to classic mode when the device is in supervised mode (iOS 9.3 and later and macOS 10.12 and later).</summary>
	public bool? ITunesBlockMusicService { get; set; }

	/// <summary>Indicates whether or not to block the user from using iTunes Radio when the device is in supervised mode (iOS 9.3 and later).</summary>
	public bool? ITunesBlockRadio { get; set; }

	/// <summary>Indicates whether or not to block keyboard auto-correction when the device is in supervised mode (iOS 8.1.3 and later).</summary>
	public bool? KeyboardBlockAutoCorrect { get; set; }

	/// <summary>Indicates whether or not to block the user from using dictation input when the device is in supervised mode.</summary>
	public bool? KeyboardBlockDictation { get; set; }

	/// <summary>Indicates whether or not to block predictive keyboards when device is in supervised mode (iOS 8.1.3 and later).</summary>
	public bool? KeyboardBlockPredictive { get; set; }

	/// <summary>Indicates whether or not to block keyboard shortcuts when the device is in supervised mode (iOS 9.0 and later).</summary>
	public bool? KeyboardBlockShortcuts { get; set; }

	/// <summary>Indicates whether or not to block keyboard spell-checking when the device is in supervised mode (iOS 8.1.3 and later).</summary>
	public bool? KeyboardBlockSpellCheck { get; set; }

	/// <summary>Indicates whether or not to allow assistive speak while in kiosk mode.</summary>
	public bool? KioskModeAllowAssistiveSpeak { get; set; }

	/// <summary>Indicates whether or not to allow access to the Assistive Touch Settings while in kiosk mode.</summary>
	public bool? KioskModeAllowAssistiveTouchSettings { get; set; }

	/// <summary>Indicates whether or not to allow device auto lock while in kiosk mode. This property's functionality is redundant with the OS default and is deprecated. Use KioskModeBlockAutoLock instead.</summary>
	public bool? KioskModeAllowAutoLock { get; set; }

	/// <summary>Indicates whether or not to allow access to the Color Inversion Settings while in kiosk mode.</summary>
	public bool? KioskModeAllowColorInversionSettings { get; set; }

	/// <summary>Indicates whether or not to allow use of the ringer switch while in kiosk mode. This property's functionality is redundant with the OS default and is deprecated. Use KioskModeBlockRingerSwitch instead.</summary>
	public bool? KioskModeAllowRingerSwitch { get; set; }

	/// <summary>Indicates whether or not to allow screen rotation while in kiosk mode. This property's functionality is redundant with the OS default and is deprecated. Use KioskModeBlockScreenRotation instead.</summary>
	public bool? KioskModeAllowScreenRotation { get; set; }

	/// <summary>Indicates whether or not to allow use of the sleep button while in kiosk mode. This property's functionality is redundant with the OS default and is deprecated. Use KioskModeBlockSleepButton instead.</summary>
	public bool? KioskModeAllowSleepButton { get; set; }

	/// <summary>Indicates whether or not to allow use of the touchscreen while in kiosk mode. This property's functionality is redundant with the OS default and is deprecated. Use KioskModeBlockTouchscreen instead.</summary>
	public bool? KioskModeAllowTouchscreen { get; set; }

	/// <summary>Indicates whether or not to allow access to the voice over settings while in kiosk mode.</summary>
	public bool? KioskModeAllowVoiceOverSettings { get; set; }

	/// <summary>Indicates whether or not to allow use of the volume buttons while in kiosk mode. This property's functionality is redundant with the OS default and is deprecated. Use KioskModeBlockVolumeButtons instead.</summary>
	public bool? KioskModeAllowVolumeButtons { get; set; }

	/// <summary>Indicates whether or not to allow access to the zoom settings while in kiosk mode.</summary>
	public bool? KioskModeAllowZoomSettings { get; set; }

	/// <summary>URL in the app store to the app to use for kiosk mode. Use if KioskModeManagedAppId is not known.</summary>
	public string? KioskModeAppStoreUrl { get; set; }

	/// <summary>ID for built-in apps to use for kiosk mode. Used when KioskModeManagedAppId and KioskModeAppStoreUrl are not set.</summary>
	public string? KioskModeBuiltInAppId { get; set; }

	/// <summary>Managed app id of the app to use for kiosk mode. If KioskModeManagedAppId is specified then KioskModeAppStoreUrl will be ignored.</summary>
	public string? KioskModeManagedAppId { get; set; }

	/// <summary>Indicates whether or not to require assistive touch while in kiosk mode.</summary>
	public bool? KioskModeRequireAssistiveTouch { get; set; }

	/// <summary>Indicates whether or not to require color inversion while in kiosk mode.</summary>
	public bool? KioskModeRequireColorInversion { get; set; }

	/// <summary>Indicates whether or not to require mono audio while in kiosk mode.</summary>
	public bool? KioskModeRequireMonoAudio { get; set; }

	/// <summary>Indicates whether or not to require voice over while in kiosk mode.</summary>
	public bool? KioskModeRequireVoiceOver { get; set; }

	/// <summary>Indicates whether or not to require zoom while in kiosk mode.</summary>
	public bool? KioskModeRequireZoom { get; set; }

	/// <summary>Indicates whether or not to block the user from using control center on the lock screen.</summary>
	public bool? LockScreenBlockControlCenter { get; set; }

	/// <summary>Indicates whether or not to block the user from using the notification view on the lock screen.</summary>
	public bool? LockScreenBlockNotificationView { get; set; }

	/// <summary>Indicates whether or not to block the user from using passbook when the device is locked.</summary>
	public bool? LockScreenBlockPassbook { get; set; }

	/// <summary>Indicates whether or not to block the user from using the Today View on the lock screen.</summary>
	public bool? LockScreenBlockTodayView { get; set; }

	/// <summary>Apps rating as in media content</summary>
	public RatingAppsType? MediaContentRatingApps { get; set; }

	/// <summary>Media content rating settings for Australia</summary>
	public MediaContentRatingAustralia? MediaContentRatingAustralia { get; set; }

	/// <summary>Media content rating settings for Canada</summary>
	public MediaContentRatingCanada? MediaContentRatingCanada { get; set; }

	/// <summary>Media content rating settings for France</summary>
	public MediaContentRatingFrance? MediaContentRatingFrance { get; set; }

	/// <summary>Media content rating settings for Germany</summary>
	public MediaContentRatingGermany? MediaContentRatingGermany { get; set; }

	/// <summary>Media content rating settings for Ireland</summary>
	public MediaContentRatingIreland? MediaContentRatingIreland { get; set; }

	/// <summary>Media content rating settings for Japan</summary>
	public MediaContentRatingJapan? MediaContentRatingJapan { get; set; }

	/// <summary>Media content rating settings for New Zealand</summary>
	public MediaContentRatingNewZealand? MediaContentRatingNewZealand { get; set; }

	/// <summary>Media content rating settings for United Kingdom</summary>
	public MediaContentRatingUnitedKingdom? MediaContentRatingUnitedKingdom { get; set; }

	/// <summary>Media content rating settings for United States</summary>
	public MediaContentRatingUnitedStates? MediaContentRatingUnitedStates { get; set; }

	/// <summary>Indicates whether or not to block the user from using the Messages app on the supervised device.</summary>
	public bool? MessagesBlocked { get; set; }

	/// <summary>List of managed apps and the network rules that applies to them. This collection can contain a maximum of 1000 elements.</summary>
	public List<IosNetworkUsageRule>? NetworkUsageRules { get; set; }

	/// <summary>Indicates whether or not to allow notifications settings modification (iOS 9.3 and later).</summary>
	public bool? NotificationsBlockSettingsModification { get; set; }

	/// <summary>Block modification of registered Touch ID fingerprints when in supervised mode.</summary>
	public bool? PasscodeBlockFingerprintModification { get; set; }

	/// <summary>Indicates whether or not to block fingerprint unlock.</summary>
	public bool? PasscodeBlockFingerprintUnlock { get; set; }

	/// <summary>Indicates whether or not to allow passcode modification on the supervised device (iOS 9.0 and later).</summary>
	public bool? PasscodeBlockModification { get; set; }

	/// <summary>Indicates whether or not to block simple passcodes.</summary>
	public bool? PasscodeBlockSimple { get; set; }

	/// <summary>Number of days before the passcode expires. Valid values 1 to 65535</summary>
	public int? PasscodeExpirationDays { get; set; }

	/// <summary>Number of character sets a passcode must contain. Valid values 0 to 4</summary>
	public int? PasscodeMinimumCharacterSetCount { get; set; }

	/// <summary>Minimum length of passcode. Valid values 4 to 14</summary>
	public int? PasscodeMinimumLength { get; set; }

	/// <summary>Minutes of inactivity before a passcode is required.</summary>
	public int? PasscodeMinutesOfInactivityBeforeLock { get; set; }

	/// <summary>Minutes of inactivity before the screen times out.</summary>
	public int? PasscodeMinutesOfInactivityBeforeScreenTimeout { get; set; }

	/// <summary>Number of previous passcodes to block. Valid values 1 to 24</summary>
	public int? PasscodePreviousPasscodeBlockCount { get; set; }

	/// <summary>Indicates whether or not to require a passcode.</summary>
	public bool? PasscodeRequired { get; set; }

	/// <summary>Possible values of required passwords.</summary>
	public RequiredPasswordType? PasscodeRequiredType { get; set; }

	/// <summary>Number of sign in failures allowed before wiping the device. Valid values 2 to 11</summary>
	public int? PasscodeSignInFailureCountBeforeWipe { get; set; }

	/// <summary>Indicates whether or not to block the user from using podcasts on the supervised device (iOS 8.0 and later).</summary>
	public bool? PodcastsBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from using Auto fill in Safari. Requires a supervised device for iOS 13 and later.</summary>
	public bool? SafariBlockAutofill { get; set; }

	/// <summary>Indicates whether or not to block the user from using Safari. Requires a supervised device for iOS 13 and later.</summary>
	public bool? SafariBlocked { get; set; }

	/// <summary>Indicates whether or not to block JavaScript in Safari.</summary>
	public bool? SafariBlockJavaScript { get; set; }

	/// <summary>Indicates whether or not to block popups in Safari.</summary>
	public bool? SafariBlockPopups { get; set; }

	/// <summary>Web Browser Cookie Settings.</summary>
	public WebBrowserCookieSettings? SafariCookieSettings { get; set; }

	/// <summary>URLs matching the patterns listed here will be considered managed.</summary>
	public List<string>? SafariManagedDomains { get; set; }

	/// <summary>Users can save passwords in Safari only from URLs matching the patterns listed here. Applies to devices in supervised mode (iOS 9.3 and later).</summary>
	public List<string>? SafariPasswordAutoFillDomains { get; set; }

	/// <summary>Indicates whether or not to require fraud warning in Safari.</summary>
	public bool? SafariRequireFraudWarning { get; set; }

	/// <summary>Indicates whether or not to block the user from taking Screenshots.</summary>
	public bool? ScreenCaptureBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from using Siri.</summary>
	public bool? SiriBlocked { get; set; }

	/// <summary>Indicates whether or not to block the user from using Siri when locked.</summary>
	public bool? SiriBlockedWhenLocked { get; set; }

	/// <summary>Indicates whether or not to block Siri from querying user-generated content when used on a supervised device.</summary>
	public bool? SiriBlockUserGeneratedContent { get; set; }

	/// <summary>Indicates whether or not to prevent Siri from dictating, or speaking profane language on supervised device.</summary>
	public bool? SiriRequireProfanityFilter { get; set; }

	/// <summary>Indicates whether or not to block Spotlight search from returning internet results on supervised device.</summary>
	public bool? SpotlightBlockInternetResults { get; set; }

	/// <summary>Indicates whether or not to block voice dialing.</summary>
	public bool? VoiceDialingBlocked { get; set; }

	/// <summary>Indicates whether or not to allow wallpaper modification on supervised device (iOS 9.0 and later) .</summary>
	public bool? WallpaperBlockModification { get; set; }

	/// <summary>Indicates whether or not to force the device to use only Wi-Fi networks from configuration profiles when the device is in supervised mode. Available for devices running iOS and iPadOS versions 14.4 and earlier. Devices running 14.5+ should use the setting, 'WiFiConnectToAllowedNetworksOnlyForced.</summary>
	public bool? WiFiConnectOnlyToConfiguredNetworks { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosGeneralDeviceConfiguration" /> and sets the default values.
	/// </summary>
	public IosGeneralDeviceConfiguration()
	{
		OdataType = "#microsoft.graph.iosGeneralDeviceConfiguration";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosGeneralDeviceConfiguration" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosGeneralDeviceConfiguration CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosGeneralDeviceConfiguration();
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
				"accountBlockModification",
				(IParseNode n) =>
				{
					AccountBlockModification = n.GetBoolValue();
				}
			},
			{
				"activationLockAllowWhenSupervised",
				(IParseNode n) =>
				{
					ActivationLockAllowWhenSupervised = n.GetBoolValue();
				}
			},
			{
				"airDropBlocked",
				(IParseNode n) =>
				{
					AirDropBlocked = n.GetBoolValue();
				}
			},
			{
				"airDropForceUnmanagedDropTarget",
				(IParseNode n) =>
				{
					AirDropForceUnmanagedDropTarget = n.GetBoolValue();
				}
			},
			{
				"airPlayForcePairingPasswordForOutgoingRequests",
				(IParseNode n) =>
				{
					AirPlayForcePairingPasswordForOutgoingRequests = n.GetBoolValue();
				}
			},
			{
				"appStoreBlockAutomaticDownloads",
				(IParseNode n) =>
				{
					AppStoreBlockAutomaticDownloads = n.GetBoolValue();
				}
			},
			{
				"appStoreBlockInAppPurchases",
				(IParseNode n) =>
				{
					AppStoreBlockInAppPurchases = n.GetBoolValue();
				}
			},
			{
				"appStoreBlockUIAppInstallation",
				(IParseNode n) =>
				{
					AppStoreBlockUIAppInstallation = n.GetBoolValue();
				}
			},
			{
				"appStoreBlocked",
				(IParseNode n) =>
				{
					AppStoreBlocked = n.GetBoolValue();
				}
			},
			{
				"appStoreRequirePassword",
				(IParseNode n) =>
				{
					AppStoreRequirePassword = n.GetBoolValue();
				}
			},
			{
				"appleNewsBlocked",
				(IParseNode n) =>
				{
					AppleNewsBlocked = n.GetBoolValue();
				}
			},
			{
				"appleWatchBlockPairing",
				(IParseNode n) =>
				{
					AppleWatchBlockPairing = n.GetBoolValue();
				}
			},
			{
				"appleWatchForceWristDetection",
				(IParseNode n) =>
				{
					AppleWatchForceWristDetection = n.GetBoolValue();
				}
			},
			{
				"appsSingleAppModeList",
				(IParseNode n) =>
				{
					IEnumerable<AppListItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<AppListItem>((ParsableFactory<AppListItem>)AppListItem.CreateFromDiscriminatorValue);
					AppsSingleAppModeList = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<AppListItem>(collectionOfObjectValues) : null);
				}
			},
			{
				"appsVisibilityList",
				(IParseNode n) =>
				{
					IEnumerable<AppListItem> collectionOfObjectValues = n.GetCollectionOfObjectValues<AppListItem>((ParsableFactory<AppListItem>)AppListItem.CreateFromDiscriminatorValue);
					AppsVisibilityList = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<AppListItem>(collectionOfObjectValues) : null);
				}
			},
			{
				"appsVisibilityListType",
				(IParseNode n) =>
				{
					AppsVisibilityListType = n.GetEnumValue<AppListType>();
				}
			},
			{
				"bluetoothBlockModification",
				(IParseNode n) =>
				{
					BluetoothBlockModification = n.GetBoolValue();
				}
			},
			{
				"cameraBlocked",
				(IParseNode n) =>
				{
					CameraBlocked = n.GetBoolValue();
				}
			},
			{
				"cellularBlockDataRoaming",
				(IParseNode n) =>
				{
					CellularBlockDataRoaming = n.GetBoolValue();
				}
			},
			{
				"cellularBlockGlobalBackgroundFetchWhileRoaming",
				(IParseNode n) =>
				{
					CellularBlockGlobalBackgroundFetchWhileRoaming = n.GetBoolValue();
				}
			},
			{
				"cellularBlockPerAppDataModification",
				(IParseNode n) =>
				{
					CellularBlockPerAppDataModification = n.GetBoolValue();
				}
			},
			{
				"cellularBlockPersonalHotspot",
				(IParseNode n) =>
				{
					CellularBlockPersonalHotspot = n.GetBoolValue();
				}
			},
			{
				"cellularBlockVoiceRoaming",
				(IParseNode n) =>
				{
					CellularBlockVoiceRoaming = n.GetBoolValue();
				}
			},
			{
				"certificatesBlockUntrustedTlsCertificates",
				(IParseNode n) =>
				{
					CertificatesBlockUntrustedTlsCertificates = n.GetBoolValue();
				}
			},
			{
				"classroomAppBlockRemoteScreenObservation",
				(IParseNode n) =>
				{
					ClassroomAppBlockRemoteScreenObservation = n.GetBoolValue();
				}
			},
			{
				"classroomAppForceUnpromptedScreenObservation",
				(IParseNode n) =>
				{
					ClassroomAppForceUnpromptedScreenObservation = n.GetBoolValue();
				}
			},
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
				"configurationProfileBlockChanges",
				(IParseNode n) =>
				{
					ConfigurationProfileBlockChanges = n.GetBoolValue();
				}
			},
			{
				"definitionLookupBlocked",
				(IParseNode n) =>
				{
					DefinitionLookupBlocked = n.GetBoolValue();
				}
			},
			{
				"deviceBlockEnableRestrictions",
				(IParseNode n) =>
				{
					DeviceBlockEnableRestrictions = n.GetBoolValue();
				}
			},
			{
				"deviceBlockEraseContentAndSettings",
				(IParseNode n) =>
				{
					DeviceBlockEraseContentAndSettings = n.GetBoolValue();
				}
			},
			{
				"deviceBlockNameModification",
				(IParseNode n) =>
				{
					DeviceBlockNameModification = n.GetBoolValue();
				}
			},
			{
				"diagnosticDataBlockSubmission",
				(IParseNode n) =>
				{
					DiagnosticDataBlockSubmission = n.GetBoolValue();
				}
			},
			{
				"diagnosticDataBlockSubmissionModification",
				(IParseNode n) =>
				{
					DiagnosticDataBlockSubmissionModification = n.GetBoolValue();
				}
			},
			{
				"documentsBlockManagedDocumentsInUnmanagedApps",
				(IParseNode n) =>
				{
					DocumentsBlockManagedDocumentsInUnmanagedApps = n.GetBoolValue();
				}
			},
			{
				"documentsBlockUnmanagedDocumentsInManagedApps",
				(IParseNode n) =>
				{
					DocumentsBlockUnmanagedDocumentsInManagedApps = n.GetBoolValue();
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
				"enterpriseAppBlockTrust",
				(IParseNode n) =>
				{
					EnterpriseAppBlockTrust = n.GetBoolValue();
				}
			},
			{
				"enterpriseAppBlockTrustModification",
				(IParseNode n) =>
				{
					EnterpriseAppBlockTrustModification = n.GetBoolValue();
				}
			},
			{
				"faceTimeBlocked",
				(IParseNode n) =>
				{
					FaceTimeBlocked = n.GetBoolValue();
				}
			},
			{
				"findMyFriendsBlocked",
				(IParseNode n) =>
				{
					FindMyFriendsBlocked = n.GetBoolValue();
				}
			},
			{
				"gameCenterBlocked",
				(IParseNode n) =>
				{
					GameCenterBlocked = n.GetBoolValue();
				}
			},
			{
				"gamingBlockGameCenterFriends",
				(IParseNode n) =>
				{
					GamingBlockGameCenterFriends = n.GetBoolValue();
				}
			},
			{
				"gamingBlockMultiplayer",
				(IParseNode n) =>
				{
					GamingBlockMultiplayer = n.GetBoolValue();
				}
			},
			{
				"hostPairingBlocked",
				(IParseNode n) =>
				{
					HostPairingBlocked = n.GetBoolValue();
				}
			},
			{
				"iBooksStoreBlockErotica",
				(IParseNode n) =>
				{
					IBooksStoreBlockErotica = n.GetBoolValue();
				}
			},
			{
				"iBooksStoreBlocked",
				(IParseNode n) =>
				{
					IBooksStoreBlocked = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockActivityContinuation",
				(IParseNode n) =>
				{
					ICloudBlockActivityContinuation = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockBackup",
				(IParseNode n) =>
				{
					ICloudBlockBackup = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockDocumentSync",
				(IParseNode n) =>
				{
					ICloudBlockDocumentSync = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockManagedAppsSync",
				(IParseNode n) =>
				{
					ICloudBlockManagedAppsSync = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockPhotoLibrary",
				(IParseNode n) =>
				{
					ICloudBlockPhotoLibrary = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockPhotoStreamSync",
				(IParseNode n) =>
				{
					ICloudBlockPhotoStreamSync = n.GetBoolValue();
				}
			},
			{
				"iCloudBlockSharedPhotoStream",
				(IParseNode n) =>
				{
					ICloudBlockSharedPhotoStream = n.GetBoolValue();
				}
			},
			{
				"iCloudRequireEncryptedBackup",
				(IParseNode n) =>
				{
					ICloudRequireEncryptedBackup = n.GetBoolValue();
				}
			},
			{
				"iTunesBlockExplicitContent",
				(IParseNode n) =>
				{
					ITunesBlockExplicitContent = n.GetBoolValue();
				}
			},
			{
				"iTunesBlockMusicService",
				(IParseNode n) =>
				{
					ITunesBlockMusicService = n.GetBoolValue();
				}
			},
			{
				"iTunesBlockRadio",
				(IParseNode n) =>
				{
					ITunesBlockRadio = n.GetBoolValue();
				}
			},
			{
				"keyboardBlockAutoCorrect",
				(IParseNode n) =>
				{
					KeyboardBlockAutoCorrect = n.GetBoolValue();
				}
			},
			{
				"keyboardBlockDictation",
				(IParseNode n) =>
				{
					KeyboardBlockDictation = n.GetBoolValue();
				}
			},
			{
				"keyboardBlockPredictive",
				(IParseNode n) =>
				{
					KeyboardBlockPredictive = n.GetBoolValue();
				}
			},
			{
				"keyboardBlockShortcuts",
				(IParseNode n) =>
				{
					KeyboardBlockShortcuts = n.GetBoolValue();
				}
			},
			{
				"keyboardBlockSpellCheck",
				(IParseNode n) =>
				{
					KeyboardBlockSpellCheck = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowAssistiveSpeak",
				(IParseNode n) =>
				{
					KioskModeAllowAssistiveSpeak = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowAssistiveTouchSettings",
				(IParseNode n) =>
				{
					KioskModeAllowAssistiveTouchSettings = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowAutoLock",
				(IParseNode n) =>
				{
					KioskModeAllowAutoLock = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowColorInversionSettings",
				(IParseNode n) =>
				{
					KioskModeAllowColorInversionSettings = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowRingerSwitch",
				(IParseNode n) =>
				{
					KioskModeAllowRingerSwitch = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowScreenRotation",
				(IParseNode n) =>
				{
					KioskModeAllowScreenRotation = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowSleepButton",
				(IParseNode n) =>
				{
					KioskModeAllowSleepButton = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowTouchscreen",
				(IParseNode n) =>
				{
					KioskModeAllowTouchscreen = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowVoiceOverSettings",
				(IParseNode n) =>
				{
					KioskModeAllowVoiceOverSettings = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowVolumeButtons",
				(IParseNode n) =>
				{
					KioskModeAllowVolumeButtons = n.GetBoolValue();
				}
			},
			{
				"kioskModeAllowZoomSettings",
				(IParseNode n) =>
				{
					KioskModeAllowZoomSettings = n.GetBoolValue();
				}
			},
			{
				"kioskModeAppStoreUrl",
				(IParseNode n) =>
				{
					KioskModeAppStoreUrl = n.GetStringValue();
				}
			},
			{
				"kioskModeBuiltInAppId",
				(IParseNode n) =>
				{
					KioskModeBuiltInAppId = n.GetStringValue();
				}
			},
			{
				"kioskModeManagedAppId",
				(IParseNode n) =>
				{
					KioskModeManagedAppId = n.GetStringValue();
				}
			},
			{
				"kioskModeRequireAssistiveTouch",
				(IParseNode n) =>
				{
					KioskModeRequireAssistiveTouch = n.GetBoolValue();
				}
			},
			{
				"kioskModeRequireColorInversion",
				(IParseNode n) =>
				{
					KioskModeRequireColorInversion = n.GetBoolValue();
				}
			},
			{
				"kioskModeRequireMonoAudio",
				(IParseNode n) =>
				{
					KioskModeRequireMonoAudio = n.GetBoolValue();
				}
			},
			{
				"kioskModeRequireVoiceOver",
				(IParseNode n) =>
				{
					KioskModeRequireVoiceOver = n.GetBoolValue();
				}
			},
			{
				"kioskModeRequireZoom",
				(IParseNode n) =>
				{
					KioskModeRequireZoom = n.GetBoolValue();
				}
			},
			{
				"lockScreenBlockControlCenter",
				(IParseNode n) =>
				{
					LockScreenBlockControlCenter = n.GetBoolValue();
				}
			},
			{
				"lockScreenBlockNotificationView",
				(IParseNode n) =>
				{
					LockScreenBlockNotificationView = n.GetBoolValue();
				}
			},
			{
				"lockScreenBlockPassbook",
				(IParseNode n) =>
				{
					LockScreenBlockPassbook = n.GetBoolValue();
				}
			},
			{
				"lockScreenBlockTodayView",
				(IParseNode n) =>
				{
					LockScreenBlockTodayView = n.GetBoolValue();
				}
			},
			{
				"mediaContentRatingApps",
				(IParseNode n) =>
				{
					MediaContentRatingApps = n.GetEnumValue<RatingAppsType>();
				}
			},
			{
				"mediaContentRatingAustralia",
				(IParseNode n) =>
				{
					MediaContentRatingAustralia = n.GetObjectValue<MediaContentRatingAustralia>((ParsableFactory<MediaContentRatingAustralia>)Microsoft.Graph.Models.MediaContentRatingAustralia.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingCanada",
				(IParseNode n) =>
				{
					MediaContentRatingCanada = n.GetObjectValue<MediaContentRatingCanada>((ParsableFactory<MediaContentRatingCanada>)Microsoft.Graph.Models.MediaContentRatingCanada.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingFrance",
				(IParseNode n) =>
				{
					MediaContentRatingFrance = n.GetObjectValue<MediaContentRatingFrance>((ParsableFactory<MediaContentRatingFrance>)Microsoft.Graph.Models.MediaContentRatingFrance.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingGermany",
				(IParseNode n) =>
				{
					MediaContentRatingGermany = n.GetObjectValue<MediaContentRatingGermany>((ParsableFactory<MediaContentRatingGermany>)Microsoft.Graph.Models.MediaContentRatingGermany.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingIreland",
				(IParseNode n) =>
				{
					MediaContentRatingIreland = n.GetObjectValue<MediaContentRatingIreland>((ParsableFactory<MediaContentRatingIreland>)Microsoft.Graph.Models.MediaContentRatingIreland.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingJapan",
				(IParseNode n) =>
				{
					MediaContentRatingJapan = n.GetObjectValue<MediaContentRatingJapan>((ParsableFactory<MediaContentRatingJapan>)Microsoft.Graph.Models.MediaContentRatingJapan.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingNewZealand",
				(IParseNode n) =>
				{
					MediaContentRatingNewZealand = n.GetObjectValue<MediaContentRatingNewZealand>((ParsableFactory<MediaContentRatingNewZealand>)Microsoft.Graph.Models.MediaContentRatingNewZealand.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingUnitedKingdom",
				(IParseNode n) =>
				{
					MediaContentRatingUnitedKingdom = n.GetObjectValue<MediaContentRatingUnitedKingdom>((ParsableFactory<MediaContentRatingUnitedKingdom>)Microsoft.Graph.Models.MediaContentRatingUnitedKingdom.CreateFromDiscriminatorValue);
				}
			},
			{
				"mediaContentRatingUnitedStates",
				(IParseNode n) =>
				{
					MediaContentRatingUnitedStates = n.GetObjectValue<MediaContentRatingUnitedStates>((ParsableFactory<MediaContentRatingUnitedStates>)Microsoft.Graph.Models.MediaContentRatingUnitedStates.CreateFromDiscriminatorValue);
				}
			},
			{
				"messagesBlocked",
				(IParseNode n) =>
				{
					MessagesBlocked = n.GetBoolValue();
				}
			},
			{
				"networkUsageRules",
				(IParseNode n) =>
				{
					IEnumerable<IosNetworkUsageRule> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosNetworkUsageRule>((ParsableFactory<IosNetworkUsageRule>)IosNetworkUsageRule.CreateFromDiscriminatorValue);
					NetworkUsageRules = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosNetworkUsageRule>(collectionOfObjectValues) : null);
				}
			},
			{
				"notificationsBlockSettingsModification",
				(IParseNode n) =>
				{
					NotificationsBlockSettingsModification = n.GetBoolValue();
				}
			},
			{
				"passcodeBlockFingerprintModification",
				(IParseNode n) =>
				{
					PasscodeBlockFingerprintModification = n.GetBoolValue();
				}
			},
			{
				"passcodeBlockFingerprintUnlock",
				(IParseNode n) =>
				{
					PasscodeBlockFingerprintUnlock = n.GetBoolValue();
				}
			},
			{
				"passcodeBlockModification",
				(IParseNode n) =>
				{
					PasscodeBlockModification = n.GetBoolValue();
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
				"passcodeMinutesOfInactivityBeforeScreenTimeout",
				(IParseNode n) =>
				{
					PasscodeMinutesOfInactivityBeforeScreenTimeout = n.GetIntValue();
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
				"passcodeSignInFailureCountBeforeWipe",
				(IParseNode n) =>
				{
					PasscodeSignInFailureCountBeforeWipe = n.GetIntValue();
				}
			},
			{
				"podcastsBlocked",
				(IParseNode n) =>
				{
					PodcastsBlocked = n.GetBoolValue();
				}
			},
			{
				"safariBlockAutofill",
				(IParseNode n) =>
				{
					SafariBlockAutofill = n.GetBoolValue();
				}
			},
			{
				"safariBlockJavaScript",
				(IParseNode n) =>
				{
					SafariBlockJavaScript = n.GetBoolValue();
				}
			},
			{
				"safariBlockPopups",
				(IParseNode n) =>
				{
					SafariBlockPopups = n.GetBoolValue();
				}
			},
			{
				"safariBlocked",
				(IParseNode n) =>
				{
					SafariBlocked = n.GetBoolValue();
				}
			},
			{
				"safariCookieSettings",
				(IParseNode n) =>
				{
					SafariCookieSettings = n.GetEnumValue<WebBrowserCookieSettings>();
				}
			},
			{
				"safariManagedDomains",
				(IParseNode n) =>
				{
					IEnumerable<string> collectionOfPrimitiveValues = n.GetCollectionOfPrimitiveValues<string>();
					SafariManagedDomains = ((collectionOfPrimitiveValues != null) ? IEnumerableExtensions.AsList<string>(collectionOfPrimitiveValues) : null);
				}
			},
			{
				"safariPasswordAutoFillDomains",
				(IParseNode n) =>
				{
					IEnumerable<string> collectionOfPrimitiveValues = n.GetCollectionOfPrimitiveValues<string>();
					SafariPasswordAutoFillDomains = ((collectionOfPrimitiveValues != null) ? IEnumerableExtensions.AsList<string>(collectionOfPrimitiveValues) : null);
				}
			},
			{
				"safariRequireFraudWarning",
				(IParseNode n) =>
				{
					SafariRequireFraudWarning = n.GetBoolValue();
				}
			},
			{
				"screenCaptureBlocked",
				(IParseNode n) =>
				{
					ScreenCaptureBlocked = n.GetBoolValue();
				}
			},
			{
				"siriBlockUserGeneratedContent",
				(IParseNode n) =>
				{
					SiriBlockUserGeneratedContent = n.GetBoolValue();
				}
			},
			{
				"siriBlocked",
				(IParseNode n) =>
				{
					SiriBlocked = n.GetBoolValue();
				}
			},
			{
				"siriBlockedWhenLocked",
				(IParseNode n) =>
				{
					SiriBlockedWhenLocked = n.GetBoolValue();
				}
			},
			{
				"siriRequireProfanityFilter",
				(IParseNode n) =>
				{
					SiriRequireProfanityFilter = n.GetBoolValue();
				}
			},
			{
				"spotlightBlockInternetResults",
				(IParseNode n) =>
				{
					SpotlightBlockInternetResults = n.GetBoolValue();
				}
			},
			{
				"voiceDialingBlocked",
				(IParseNode n) =>
				{
					VoiceDialingBlocked = n.GetBoolValue();
				}
			},
			{
				"wallpaperBlockModification",
				(IParseNode n) =>
				{
					WallpaperBlockModification = n.GetBoolValue();
				}
			},
			{
				"wiFiConnectOnlyToConfiguredNetworks",
				(IParseNode n) =>
				{
					WiFiConnectOnlyToConfiguredNetworks = n.GetBoolValue();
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
		writer.WriteBoolValue("accountBlockModification", AccountBlockModification);
		writer.WriteBoolValue("activationLockAllowWhenSupervised", ActivationLockAllowWhenSupervised);
		writer.WriteBoolValue("airDropBlocked", AirDropBlocked);
		writer.WriteBoolValue("airDropForceUnmanagedDropTarget", AirDropForceUnmanagedDropTarget);
		writer.WriteBoolValue("airPlayForcePairingPasswordForOutgoingRequests", AirPlayForcePairingPasswordForOutgoingRequests);
		writer.WriteBoolValue("appleNewsBlocked", AppleNewsBlocked);
		writer.WriteBoolValue("appleWatchBlockPairing", AppleWatchBlockPairing);
		writer.WriteBoolValue("appleWatchForceWristDetection", AppleWatchForceWristDetection);
		writer.WriteCollectionOfObjectValues<AppListItem>("appsSingleAppModeList", (IEnumerable<AppListItem>)AppsSingleAppModeList);
		writer.WriteBoolValue("appStoreBlockAutomaticDownloads", AppStoreBlockAutomaticDownloads);
		writer.WriteBoolValue("appStoreBlocked", AppStoreBlocked);
		writer.WriteBoolValue("appStoreBlockInAppPurchases", AppStoreBlockInAppPurchases);
		writer.WriteBoolValue("appStoreBlockUIAppInstallation", AppStoreBlockUIAppInstallation);
		writer.WriteBoolValue("appStoreRequirePassword", AppStoreRequirePassword);
		writer.WriteCollectionOfObjectValues<AppListItem>("appsVisibilityList", (IEnumerable<AppListItem>)AppsVisibilityList);
		writer.WriteEnumValue<AppListType>("appsVisibilityListType", AppsVisibilityListType);
		writer.WriteBoolValue("bluetoothBlockModification", BluetoothBlockModification);
		writer.WriteBoolValue("cameraBlocked", CameraBlocked);
		writer.WriteBoolValue("cellularBlockDataRoaming", CellularBlockDataRoaming);
		writer.WriteBoolValue("cellularBlockGlobalBackgroundFetchWhileRoaming", CellularBlockGlobalBackgroundFetchWhileRoaming);
		writer.WriteBoolValue("cellularBlockPerAppDataModification", CellularBlockPerAppDataModification);
		writer.WriteBoolValue("cellularBlockPersonalHotspot", CellularBlockPersonalHotspot);
		writer.WriteBoolValue("cellularBlockVoiceRoaming", CellularBlockVoiceRoaming);
		writer.WriteBoolValue("certificatesBlockUntrustedTlsCertificates", CertificatesBlockUntrustedTlsCertificates);
		writer.WriteBoolValue("classroomAppBlockRemoteScreenObservation", ClassroomAppBlockRemoteScreenObservation);
		writer.WriteBoolValue("classroomAppForceUnpromptedScreenObservation", ClassroomAppForceUnpromptedScreenObservation);
		writer.WriteEnumValue<AppListType>("compliantAppListType", CompliantAppListType);
		writer.WriteCollectionOfObjectValues<AppListItem>("compliantAppsList", (IEnumerable<AppListItem>)CompliantAppsList);
		writer.WriteBoolValue("configurationProfileBlockChanges", ConfigurationProfileBlockChanges);
		writer.WriteBoolValue("definitionLookupBlocked", DefinitionLookupBlocked);
		writer.WriteBoolValue("deviceBlockEnableRestrictions", DeviceBlockEnableRestrictions);
		writer.WriteBoolValue("deviceBlockEraseContentAndSettings", DeviceBlockEraseContentAndSettings);
		writer.WriteBoolValue("deviceBlockNameModification", DeviceBlockNameModification);
		writer.WriteBoolValue("diagnosticDataBlockSubmission", DiagnosticDataBlockSubmission);
		writer.WriteBoolValue("diagnosticDataBlockSubmissionModification", DiagnosticDataBlockSubmissionModification);
		writer.WriteBoolValue("documentsBlockManagedDocumentsInUnmanagedApps", DocumentsBlockManagedDocumentsInUnmanagedApps);
		writer.WriteBoolValue("documentsBlockUnmanagedDocumentsInManagedApps", DocumentsBlockUnmanagedDocumentsInManagedApps);
		writer.WriteCollectionOfPrimitiveValues<string>("emailInDomainSuffixes", (IEnumerable<string>)EmailInDomainSuffixes);
		writer.WriteBoolValue("enterpriseAppBlockTrust", EnterpriseAppBlockTrust);
		writer.WriteBoolValue("enterpriseAppBlockTrustModification", EnterpriseAppBlockTrustModification);
		writer.WriteBoolValue("faceTimeBlocked", FaceTimeBlocked);
		writer.WriteBoolValue("findMyFriendsBlocked", FindMyFriendsBlocked);
		writer.WriteBoolValue("gameCenterBlocked", GameCenterBlocked);
		writer.WriteBoolValue("gamingBlockGameCenterFriends", GamingBlockGameCenterFriends);
		writer.WriteBoolValue("gamingBlockMultiplayer", GamingBlockMultiplayer);
		writer.WriteBoolValue("hostPairingBlocked", HostPairingBlocked);
		writer.WriteBoolValue("iBooksStoreBlocked", IBooksStoreBlocked);
		writer.WriteBoolValue("iBooksStoreBlockErotica", IBooksStoreBlockErotica);
		writer.WriteBoolValue("iCloudBlockActivityContinuation", ICloudBlockActivityContinuation);
		writer.WriteBoolValue("iCloudBlockBackup", ICloudBlockBackup);
		writer.WriteBoolValue("iCloudBlockDocumentSync", ICloudBlockDocumentSync);
		writer.WriteBoolValue("iCloudBlockManagedAppsSync", ICloudBlockManagedAppsSync);
		writer.WriteBoolValue("iCloudBlockPhotoLibrary", ICloudBlockPhotoLibrary);
		writer.WriteBoolValue("iCloudBlockPhotoStreamSync", ICloudBlockPhotoStreamSync);
		writer.WriteBoolValue("iCloudBlockSharedPhotoStream", ICloudBlockSharedPhotoStream);
		writer.WriteBoolValue("iCloudRequireEncryptedBackup", ICloudRequireEncryptedBackup);
		writer.WriteBoolValue("iTunesBlockExplicitContent", ITunesBlockExplicitContent);
		writer.WriteBoolValue("iTunesBlockMusicService", ITunesBlockMusicService);
		writer.WriteBoolValue("iTunesBlockRadio", ITunesBlockRadio);
		writer.WriteBoolValue("keyboardBlockAutoCorrect", KeyboardBlockAutoCorrect);
		writer.WriteBoolValue("keyboardBlockDictation", KeyboardBlockDictation);
		writer.WriteBoolValue("keyboardBlockPredictive", KeyboardBlockPredictive);
		writer.WriteBoolValue("keyboardBlockShortcuts", KeyboardBlockShortcuts);
		writer.WriteBoolValue("keyboardBlockSpellCheck", KeyboardBlockSpellCheck);
		writer.WriteBoolValue("kioskModeAllowAssistiveSpeak", KioskModeAllowAssistiveSpeak);
		writer.WriteBoolValue("kioskModeAllowAssistiveTouchSettings", KioskModeAllowAssistiveTouchSettings);
		writer.WriteBoolValue("kioskModeAllowAutoLock", KioskModeAllowAutoLock);
		writer.WriteBoolValue("kioskModeAllowColorInversionSettings", KioskModeAllowColorInversionSettings);
		writer.WriteBoolValue("kioskModeAllowRingerSwitch", KioskModeAllowRingerSwitch);
		writer.WriteBoolValue("kioskModeAllowScreenRotation", KioskModeAllowScreenRotation);
		writer.WriteBoolValue("kioskModeAllowSleepButton", KioskModeAllowSleepButton);
		writer.WriteBoolValue("kioskModeAllowTouchscreen", KioskModeAllowTouchscreen);
		writer.WriteBoolValue("kioskModeAllowVoiceOverSettings", KioskModeAllowVoiceOverSettings);
		writer.WriteBoolValue("kioskModeAllowVolumeButtons", KioskModeAllowVolumeButtons);
		writer.WriteBoolValue("kioskModeAllowZoomSettings", KioskModeAllowZoomSettings);
		writer.WriteStringValue("kioskModeAppStoreUrl", KioskModeAppStoreUrl);
		writer.WriteStringValue("kioskModeBuiltInAppId", KioskModeBuiltInAppId);
		writer.WriteStringValue("kioskModeManagedAppId", KioskModeManagedAppId);
		writer.WriteBoolValue("kioskModeRequireAssistiveTouch", KioskModeRequireAssistiveTouch);
		writer.WriteBoolValue("kioskModeRequireColorInversion", KioskModeRequireColorInversion);
		writer.WriteBoolValue("kioskModeRequireMonoAudio", KioskModeRequireMonoAudio);
		writer.WriteBoolValue("kioskModeRequireVoiceOver", KioskModeRequireVoiceOver);
		writer.WriteBoolValue("kioskModeRequireZoom", KioskModeRequireZoom);
		writer.WriteBoolValue("lockScreenBlockControlCenter", LockScreenBlockControlCenter);
		writer.WriteBoolValue("lockScreenBlockNotificationView", LockScreenBlockNotificationView);
		writer.WriteBoolValue("lockScreenBlockPassbook", LockScreenBlockPassbook);
		writer.WriteBoolValue("lockScreenBlockTodayView", LockScreenBlockTodayView);
		writer.WriteEnumValue<RatingAppsType>("mediaContentRatingApps", MediaContentRatingApps);
		writer.WriteObjectValue<MediaContentRatingAustralia>("mediaContentRatingAustralia", MediaContentRatingAustralia, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingCanada>("mediaContentRatingCanada", MediaContentRatingCanada, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingFrance>("mediaContentRatingFrance", MediaContentRatingFrance, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingGermany>("mediaContentRatingGermany", MediaContentRatingGermany, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingIreland>("mediaContentRatingIreland", MediaContentRatingIreland, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingJapan>("mediaContentRatingJapan", MediaContentRatingJapan, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingNewZealand>("mediaContentRatingNewZealand", MediaContentRatingNewZealand, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingUnitedKingdom>("mediaContentRatingUnitedKingdom", MediaContentRatingUnitedKingdom, Array.Empty<IParsable>());
		writer.WriteObjectValue<MediaContentRatingUnitedStates>("mediaContentRatingUnitedStates", MediaContentRatingUnitedStates, Array.Empty<IParsable>());
		writer.WriteBoolValue("messagesBlocked", MessagesBlocked);
		writer.WriteCollectionOfObjectValues<IosNetworkUsageRule>("networkUsageRules", (IEnumerable<IosNetworkUsageRule>)NetworkUsageRules);
		writer.WriteBoolValue("notificationsBlockSettingsModification", NotificationsBlockSettingsModification);
		writer.WriteBoolValue("passcodeBlockFingerprintModification", PasscodeBlockFingerprintModification);
		writer.WriteBoolValue("passcodeBlockFingerprintUnlock", PasscodeBlockFingerprintUnlock);
		writer.WriteBoolValue("passcodeBlockModification", PasscodeBlockModification);
		writer.WriteBoolValue("passcodeBlockSimple", PasscodeBlockSimple);
		writer.WriteIntValue("passcodeExpirationDays", PasscodeExpirationDays);
		writer.WriteIntValue("passcodeMinimumCharacterSetCount", PasscodeMinimumCharacterSetCount);
		writer.WriteIntValue("passcodeMinimumLength", PasscodeMinimumLength);
		writer.WriteIntValue("passcodeMinutesOfInactivityBeforeLock", PasscodeMinutesOfInactivityBeforeLock);
		writer.WriteIntValue("passcodeMinutesOfInactivityBeforeScreenTimeout", PasscodeMinutesOfInactivityBeforeScreenTimeout);
		writer.WriteIntValue("passcodePreviousPasscodeBlockCount", PasscodePreviousPasscodeBlockCount);
		writer.WriteBoolValue("passcodeRequired", PasscodeRequired);
		writer.WriteEnumValue<RequiredPasswordType>("passcodeRequiredType", PasscodeRequiredType);
		writer.WriteIntValue("passcodeSignInFailureCountBeforeWipe", PasscodeSignInFailureCountBeforeWipe);
		writer.WriteBoolValue("podcastsBlocked", PodcastsBlocked);
		writer.WriteBoolValue("safariBlockAutofill", SafariBlockAutofill);
		writer.WriteBoolValue("safariBlocked", SafariBlocked);
		writer.WriteBoolValue("safariBlockJavaScript", SafariBlockJavaScript);
		writer.WriteBoolValue("safariBlockPopups", SafariBlockPopups);
		writer.WriteEnumValue<WebBrowserCookieSettings>("safariCookieSettings", SafariCookieSettings);
		writer.WriteCollectionOfPrimitiveValues<string>("safariManagedDomains", (IEnumerable<string>)SafariManagedDomains);
		writer.WriteCollectionOfPrimitiveValues<string>("safariPasswordAutoFillDomains", (IEnumerable<string>)SafariPasswordAutoFillDomains);
		writer.WriteBoolValue("safariRequireFraudWarning", SafariRequireFraudWarning);
		writer.WriteBoolValue("screenCaptureBlocked", ScreenCaptureBlocked);
		writer.WriteBoolValue("siriBlocked", SiriBlocked);
		writer.WriteBoolValue("siriBlockedWhenLocked", SiriBlockedWhenLocked);
		writer.WriteBoolValue("siriBlockUserGeneratedContent", SiriBlockUserGeneratedContent);
		writer.WriteBoolValue("siriRequireProfanityFilter", SiriRequireProfanityFilter);
		writer.WriteBoolValue("spotlightBlockInternetResults", SpotlightBlockInternetResults);
		writer.WriteBoolValue("voiceDialingBlocked", VoiceDialingBlocked);
		writer.WriteBoolValue("wallpaperBlockModification", WallpaperBlockModification);
		writer.WriteBoolValue("wiFiConnectOnlyToConfiguredNetworks", WiFiConnectOnlyToConfiguredNetworks);
	}
}
