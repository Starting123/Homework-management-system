import 'package:flutter/material.dart';

class CustomScaffold extends StatelessWidget {
  const CustomScaffold({super.key, required this.child, this.title});

  final Widget child;
  final String? title;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.grey[200],
      appBar: title != null
          ? AppBar(
              title: Text(title!),
              backgroundColor: Theme.of(context).colorScheme.primary,
              foregroundColor: Theme.of(context).colorScheme.onPrimary,
            )
          : null,
      body: Center(
        child: Container(
          constraints: const BoxConstraints(maxWidth: 430),
          width: double.infinity,
          height: double.infinity,
          color: Colors.white,
          child: child,
        ),
      ),
    );
  }
}
