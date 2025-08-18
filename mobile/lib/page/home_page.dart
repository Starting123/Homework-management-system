import 'package:flutter/material.dart';
import 'package:mobile/widget/custom_scaffold.dart';
import 'package:mobile/constants/app_colors.dart';

class HomePage extends StatelessWidget {
  const HomePage({super.key});

  @override
  Widget build(BuildContext context) {
    return CustomScaffold(
      title: 'Homework Management',
      child: Padding(
        padding: const EdgeInsets.all(16.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Welcome Section
            Card(
              child: Padding(
                padding: const EdgeInsets.all(20.0),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'Welcome to Homework Management',
                      style: Theme.of(context).textTheme.headlineSmall,
                    ),
                    const SizedBox(height: 8),
                    Text(
                      'Organize and track your homework assignments efficiently',
                      style: Theme.of(context).textTheme.bodyMedium,
                    ),
                  ],
                ),
              ),
            ),

            const SizedBox(height: 24),

            // Quick Actions
            Text(
              'Quick Actions',
              style: Theme.of(context).textTheme.titleLarge,
            ),
            const SizedBox(height: 16),

            Row(
              children: [
                Expanded(
                  child: ElevatedButton.icon(
                    onPressed: () {},
                    icon: const Icon(Icons.add),
                    label: const Text('Add Homework'),
                  ),
                ),
                const SizedBox(width: 12),
                Expanded(
                  child: OutlinedButton.icon(
                    onPressed: () {},
                    icon: const Icon(Icons.list),
                    label: const Text('View All'),
                  ),
                ),
              ],
            ),

            const SizedBox(height: 24),

            // Recent Homework
            Text(
              'Recent Homework',
              style: Theme.of(context).textTheme.titleLarge,
            ),
            const SizedBox(height: 16),

            // Example homework items
            Card(
              child: ListTile(
                leading: CircleAvatar(
                  backgroundColor: AppColors.primary,
                  child: const Icon(Icons.book, color: AppColors.textInverse),
                ),
                title: const Text('Math Assignment'),
                subtitle: const Text('Due: Tomorrow'),
                trailing: const Icon(Icons.arrow_forward_ios, size: 16),
                onTap: () {},
              ),
            ),

            const SizedBox(height: 8),

            Card(
              child: ListTile(
                leading: CircleAvatar(
                  backgroundColor: AppColors.secondary,
                  child: const Icon(
                    Icons.science,
                    color: AppColors.textInverse,
                  ),
                ),
                title: const Text('Science Project'),
                subtitle: const Text('Due: Next Week'),
                trailing: const Icon(Icons.arrow_forward_ios, size: 16),
                onTap: () {},
              ),
            ),

            const SizedBox(height: 8),

            Card(
              child: ListTile(
                leading: CircleAvatar(
                  backgroundColor: AppColors.info,
                  child: const Icon(
                    Icons.language,
                    color: AppColors.textInverse,
                  ),
                ),
                title: const Text('English Essay'),
                subtitle: const Text('Due: Friday'),
                trailing: const Icon(Icons.arrow_forward_ios, size: 16),
                onTap: () {},
              ),
            ),

            const Spacer(),

            // Bottom action
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: () {},
                child: const Text('View All Homework'),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
