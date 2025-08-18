import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../page/home_page.dart';

class AppRoutes {
  static const String homePage = '/';

  static GlobalKey<NavigatorState> goRouteKey = GlobalKey<NavigatorState>();

  static final GoRouter router = GoRouter(
    navigatorKey: goRouteKey,
    initialLocation: homePage,
    routes: [
      GoRoute(path: homePage, builder: (context, state) => const HomePage()),
    ],
    debugLogDiagnostics: false,
    redirect: (context, state) {
      print('Redirecting: ${state.uri}');
      return null;
    },
  );
}
