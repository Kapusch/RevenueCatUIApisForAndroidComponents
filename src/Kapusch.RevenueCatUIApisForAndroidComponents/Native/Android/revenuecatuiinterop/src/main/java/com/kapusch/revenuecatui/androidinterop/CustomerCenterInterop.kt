package com.kapusch.revenuecatui.androidinterop

import android.content.Context
import android.content.Intent
import com.revenuecat.purchases.ui.revenuecatui.customercenter.ShowCustomerCenter

/** Static entry points called from .NET through JNI. */
object CustomerCenterInterop {
    /** The intent of RevenueCatUI's Customer Center activity, from its [ShowCustomerCenter] contract. */
    @JvmStatic
    fun createIntent(context: Context): Intent = ShowCustomerCenter().createIntent(context, Unit)
}
