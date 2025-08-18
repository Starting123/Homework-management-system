import 'package:flutter/material.dart';
import 'package:fluttertoast/fluttertoast.dart';

enum ToastType { success, error, warning, info }

class ToastWidget {
  static void show({
    required String message,
    required ToastType type,
    Toast duration = Toast.LENGTH_LONG,
    ToastGravity gravity = ToastGravity.TOP,
  }) {
    Color backgroundColor;
    Color textColor;
    String icon;

    switch (type) {
      case ToastType.success:
        backgroundColor = Colors.green;
        textColor = Colors.white;
        icon = '✅ ';
        break;
      case ToastType.error:
        backgroundColor = Colors.red;
        textColor = Colors.white;
        icon = '❌ ';
        break;
      case ToastType.warning:
        backgroundColor = Colors.orange;
        textColor = Colors.white;
        icon = '⚠️ ';
        break;
      case ToastType.info:
        backgroundColor = Colors.blue;
        textColor = Colors.white;
        icon = 'ℹ️ ';
        break;
    }

    Fluttertoast.showToast(
      msg: '$icon$message',
      toastLength: duration,
      gravity: gravity,
      backgroundColor: backgroundColor,
      textColor: textColor,
      fontSize: 16.0,
    );
  }

  static void showSuccess(String message) {
    show(message: message, type: ToastType.success);
  }

  static void showError(String message) {
    show(message: message, type: ToastType.error);
  }

  static void showWarning(String message) {
    show(message: message, type: ToastType.warning);
  }

  static void showInfo(String message) {
    show(message: message, type: ToastType.info);
  }

  static void showErrorWithException(String message, dynamic exception) {
    showError('$message: $exception');
  }

  static void showNetworkError() {
    showError('Network error. Please check your connection.');
  }

  static void showValidationError(String field) {
    showError('Please enter valid $field');
  }

  static void showLoadingSuccess(String action) {
    showSuccess('$action completed successfully');
  }

  static void showLoadingError(String action) {
    showError('Failed to $action. Please try again.');
  }
}
