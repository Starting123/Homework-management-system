import 'package:flutter/material.dart';
import 'package:get/get.dart';
import 'package:go_router/go_router.dart';
import '../models/user_model.dart';
import '../service/line_auth_service.dart';
import '../service/user_service.dart';
import '../widget/toast_widget.dart';

class UserController extends GetxController {
  final Rx<UserModel?> user = Rx<UserModel?>(null);
  final RxBool isLoading = false.obs;
  final RxBool isAuthenticated = false.obs;
  final RxBool isFormSubmitted = false.obs;

  final RxString lineUserId = ''.obs;
  final RxString lineDisplayName = ''.obs;
  final RxString lineImage = ''.obs;

  @override
  void onInit() {
    super.onInit();
    checkAuthenticationStatus();
  }

  Future<void> checkAuthenticationStatus() async {
    isAuthenticated.value = false;
  }

  void checkAuthAndRedirect(BuildContext context) {
    if (!isAuthenticated.value) {
      context.go('/login');
      return;
    }

    if (isAuthenticated.value && !isFormSubmitted.value) {
      context.go('/user-form');
      return;
    }

    if (!isStudent) {
      context.go('/login');
      return;
    }
  }

  Future<bool> loginWithLine(BuildContext context) async {
    try {
      isLoading.value = true;

      final lineUserData = await LineAuthService.getLineUserData();

      if (lineUserData != null) {
        lineUserId.value = lineUserData.lineUserId;
        lineDisplayName.value = lineUserData.displayName;
        lineImage.value =
            lineUserData.linePictureUrl ?? 'https://via.placeholder.com/150';

        final response = await UserService().loginWithLine(
          lineUserData.lineUserId,
        );

        if (response != null && response.statusCode == 200) {
          final userModel = UserModel.fromJson(response.data);

          if (userModel.role == 'Student' && userModel.userId.isNotEmpty) {
            user.value = userModel;
            isAuthenticated.value = true;
            isFormSubmitted.value = true;
            context.go('/');
            return true;
          } else {
            ToastWidget.showError('Only students can access this application.');
            return false;
          }
        } else {
          isAuthenticated.value = true;
          isFormSubmitted.value = false;
          context.go('/user-form');
          return false;
        }
      } else {
        ToastWidget.showError('Failed to get Line user data');
        return false;
      }
    } catch (e) {
      ToastWidget.showErrorWithException('Failed to login with Line', e);
      return false;
    } finally {
      isLoading.value = false;
    }
  }

  Future<bool> submitUserForm({
    required String firstName,
    required String lastName,
    required String nickname,
    required String lineId,
    required BuildContext context,
  }) async {
    try {
      isLoading.value = true;

      final response = await UserService().submitUserForm(
        lineUserId: lineUserId.value,
        firstName: firstName,
        lastName: lastName,
        nickname: nickname,
        lineId: lineId,
      );

      if (response != null) {
        final userModel = UserModel.fromJson(response.data);

        if (userModel.role == 'Student' && userModel.userId.isNotEmpty) {
          user.value = userModel;
          isAuthenticated.value = true;
          isFormSubmitted.value = true;
          context.go('/');
          return true;
        } else {
          ToastWidget.showError('Only students can access this application.');
          return false;
        }
      } else {
        ToastWidget.showLoadingError('submit form');
        return false;
      }
    } catch (e) {
      ToastWidget.showErrorWithException('Failed to submit form', "");
      return false;
    } finally {
      isLoading.value = false;
    }
  }

  void goToHome(BuildContext context) {
    checkAuthAndRedirect(context);
    if (isAuthenticated.value && isFormSubmitted.value && isStudent) {
      context.go('/');
    }
  }

  void goToProfile(BuildContext context) {
    checkAuthAndRedirect(context);
    if (isAuthenticated.value && isFormSubmitted.value && isStudent) {
      context.go('/profile');
    }
  }

  bool get isLoggedIn => isAuthenticated.value && user.value != null;
  bool get isStudent => user.value?.role == 'Student';
  bool get hasValidUser => user.value?.userId.isNotEmpty == true;
  bool get canAccessApp =>
      isAuthenticated.value && isFormSubmitted.value && isStudent;
}
