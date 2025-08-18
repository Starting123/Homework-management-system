import 'package:flutter/material.dart';
import 'package:get/get.dart';
import '../controller/loading_controller.dart';

class CustomScaffold extends StatelessWidget {
  const CustomScaffold({super.key, required this.child, this.title});

  final Widget child;
  final String? title;

  @override
  Widget build(BuildContext context) {
    final loadingController = Get.find<LoadingController>();

    return Scaffold(
      backgroundColor: Colors.grey[200],
      appBar: title != null
          ? AppBar(
              title: Text(title!),
              backgroundColor: Theme.of(context).colorScheme.primary,
              foregroundColor: Theme.of(context).colorScheme.onPrimary,
            )
          : null,
      body: Stack(
        children: [
          Center(
            child: Container(
              constraints: const BoxConstraints(maxWidth: 430),
              width: double.infinity,
              height: double.infinity,
              color: Colors.white,
              child: child,
            ),
          ),
          Obx(() {
            if (loadingController.isLoading) {
              return Container(
                color: Colors.black.withOpacity(0.3),
                child: const Center(child: CircularProgressIndicator()),
              );
            }
            return const SizedBox.shrink();
          }),
        ],
      ),
    );
  }
}
