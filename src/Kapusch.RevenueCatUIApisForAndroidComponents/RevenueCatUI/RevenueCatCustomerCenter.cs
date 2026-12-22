using Android.Content;
using Android.Runtime;

namespace Kapusch.RevenueCatUI.Android;

/// <summary>
/// Opens RevenueCatUI's Customer Center. Configure the core SDK (<c>Purchases</c>) first.
/// </summary>
public static class RevenueCatCustomerCenter
{
	private const string InteropClass = "com/kapusch/revenuecatui/androidinterop/CustomerCenterInterop";

	private static readonly IntPtr Class = JNIEnv.NewGlobalRef(JNIEnv.FindClass(InteropClass));

	/// <summary>
	/// The intent of RevenueCatUI's Customer Center activity (its <c>ShowCustomerCenter</c> contract). Start it
	/// from an Activity; it closes itself.
	/// </summary>
	/// <remarks>
	/// The activity reports its events to the core SDK's listener,
	/// <c>Purchases.SharedInstance.CustomerCenterListener</c>.
	/// </remarks>
	public static Intent CreateIntent(Context context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var intent = JNIEnv.CallStaticObjectMethod(
			Class,
			JNIEnv.GetStaticMethodID(Class, "createIntent", "(Landroid/content/Context;)Landroid/content/Intent;"),
			new JValue(context)
		);
		return Java.Lang.Object.GetObject<Intent>(intent, JniHandleOwnership.TransferLocalRef)
			?? throw new InvalidOperationException("RevenueCatUI did not create a Customer Center intent.");
	}
}
