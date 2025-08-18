import 'package:get/get.dart';

class LoadingController extends GetxController {
  var loadingCount = 0.obs;

  void showLoading() {
    loadingCount.value++;
  }

  void hideLoading() {
    if (loadingCount.value > 0) {
      loadingCount.value--;
    }
    update();
  }

  bool get isLoading => loadingCount.value > 0;
}
