import 'package:flutter_line_liff/flutter_line_liff.dart';
import 'user_service.dart';
import '../models/user_model.dart';
import '../constants/line_config.dart';

class LineAuthService {
  final UserService userService = UserService();
  static bool _isInitialized = false;

  static Future<void> initializeLiff() async {
    if (_isInitialized) return;

    try {
      await FlutterLineLiff.instance.init(
        config: Config(liffId: LineConfig.liffId),
      );
      _isInitialized = true;
    } catch (e) {}
  }

  static Future<UserModel?> getLineUserData() async {
    try {
      final isLoggedIn = FlutterLineLiff.instance.isLoggedIn;

      if (!isLoggedIn) {
        FlutterLineLiff.instance.login();
      }

      final profile = await FlutterLineLiff.instance.profile;

      return UserModel(
        userId: '',
        firstName: '',
        lastName: '',
        nickname: '',
        lineUserId: profile.userId,
        lineId: '',
        linePictureUrl: profile.pictureUrl,
        role: 'Student',
      );
    } catch (e) {
      print('Get real Line user data error: $e');
      return null;
    }
  }

  static Future<void> submitUserForm({
    required String lineUserId,
    required String firstName,
    required String lastName,
    required String nickname,
    required String lineId,
  }) async {
    try {
      await UserService().submitUserForm(
        lineUserId: lineUserId,
        firstName: firstName,
        lastName: lastName,
        nickname: nickname,
        lineId: lineId,
      );
    } catch (e) {
      print('Submit form error: $e');
    }
  }

  static bool get isLiffAvailable => _isInitialized;
}
