import 'package:flutter/material.dart';
import 'package:get/get.dart';
import 'package:mobile/constants/app_theme.dart' show AppTheme;
import 'package:mobile/controller/auth_controller.dart';
import 'package:mobile/controller/loading_controller.dart';
import 'package:mobile/controller/user_controller.dart';

import 'router/app_routes.dart';
import 'service/line_auth_service.dart';
import 'util/shared_preferences_service.dart';

void main() async {
  WidgetsFlutterBinding.ensureInitialized();

  await LineAuthService.initializeLiff();

  Get.put(LoadingController());
  Get.put(UserController());
  Get.put(AuthController());
  await SharedPreferencesService.init();
  runApp(const MyApp());
}

class MyApp extends StatefulWidget {
  const MyApp({super.key});

  @override
  State<MyApp> createState() => _MyAppState();
}

class _MyAppState extends State<MyApp> {
  final userController = Get.find<UserController>();

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) async {
      await userController.loginWithLine(context);
    });
  }

  @override
  Widget build(BuildContext context) {
    return MaterialApp.router(
      title: 'การบ้าน',
      theme: AppTheme.lightTheme,
      darkTheme: AppTheme.darkTheme,
      debugShowCheckedModeBanner: false,
      routerConfig: AppRoutes.router,
    );
  }
}
