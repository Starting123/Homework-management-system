import 'package:go_router/go_router.dart';
import 'package:flutter/material.dart';
import '../page/home_page.dart';
import '../page/login_page.dart';
import '../page/profile_page.dart';
import '../page/user_form_page.dart';
import '../controller/auth_controller.dart';
import 'package:get/get.dart';

class AppRoutes {
  static const String home = '/';
  static const String login = '/login';
  static const String profile = '/profile';
  static const String userForm = '/user-form';

  static final GoRouter router = GoRouter(
    initialLocation: login,
    routes: [
      GoRoute(path: home, builder: (context, state) => const HomePage()),
      GoRoute(path: login, builder: (context, state) => const LoginPage()),
      GoRoute(
        path: userForm,
        builder: (context, state) => const UserFormPage(),
      ),
      GoRoute(path: profile, builder: (context, state) => ProfilePage()),
    ],
    redirect: (context, state) {
      print('redirect: ${state.uri}');

      return null;
    },
  );
}
