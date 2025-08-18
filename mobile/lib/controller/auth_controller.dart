import 'package:flutter/material.dart';
import 'package:get/get.dart';
import 'package:go_router/go_router.dart';
import 'user_controller.dart';

class AuthController extends GetxController {
  final UserController userController = Get.find<UserController>();

  bool canAccessRoute(String route) {
    final publicRoutes = ['/login', '/user-form'];

    if (publicRoutes.contains(route)) {
      return true;
    }

    if (!userController.isAuthenticated.value) {
      return false;
    }

    if (!userController.isFormSubmitted.value) {
      return false;
    }

    if (!userController.isStudent) {
      return false;
    }

    return true;
  }

  bool get canAccessApp => userController.canAccessApp;

  String get userStatus {
    if (!userController.isAuthenticated.value) {
      return 'not_authenticated';
    }
    if (!userController.isFormSubmitted.value) {
      return 'form_not_submitted';
    }
    if (!userController.isStudent) {
      return 'not_student';
    }
    return 'authenticated';
  }
}
