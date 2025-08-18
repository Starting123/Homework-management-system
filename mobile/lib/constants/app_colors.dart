import 'package:flutter/material.dart';

class AppColors {
  // Primary Colors
  static const Color primary = Color(0xFF1A1A1A); // Dark gray/black
  static const Color primaryLight = Color(0xFF2D2D2D); // Lighter dark gray
  static const Color primaryDark = Color(0xFF000000); // Pure black

  // Secondary Colors
  static const Color secondary = Color(0xFF666666); // Medium gray
  static const Color secondaryLight = Color(0xFF999999); // Light gray
  static const Color secondaryDark = Color(0xFF404040); // Dark gray

  // Background Colors
  static const Color background = Color(0xFFFFFFFF); // Pure white
  static const Color backgroundSecondary = Color(
    0xFFF5F5F5,
  ); // Light gray background
  static const Color surface = Color(0xFFFFFFFF); // White surface

  // Text Colors
  static const Color textPrimary = Color(0xFF1A1A1A); // Dark text
  static const Color textSecondary = Color(0xFF666666); // Medium gray text
  static const Color textLight = Color(0xFF999999); // Light gray text
  static const Color textInverse = Color(
    0xFFFFFFFF,
  ); // White text on dark backgrounds

  // Border Colors
  static const Color border = Color(0xFFE0E0E0); // Light gray border
  static const Color borderDark = Color(0xFFCCCCCC); // Darker gray border

  // Status Colors
  static const Color success = Color(0xFF4CAF50); // Green for success
  static const Color error = Color(0xFFF44336); // Red for errors
  static const Color warning = Color(0xFFFF9800); // Orange for warnings
  static const Color info = Color(0xFF2196F3); // Blue for info

  // Shadow Colors
  static const Color shadow = Color(0x1A000000); // Black with 10% opacity
  static const Color shadowLight = Color(0x0A000000); // Black with 4% opacity
}
