import 'package:go_router/go_router.dart';

import '../page/home_page.dart';
import '../page/profile_page.dart';
import '../page/user_form_page.dart';

class AppRoutes {
  static const String home = '/';
  static const String profile = '/profile';
  static const String userForm = '/user-form';

  static final GoRouter router = GoRouter(
    initialLocation: userForm,
    routes: [
      GoRoute(path: home, builder: (context, state) => const HomePage()),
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
