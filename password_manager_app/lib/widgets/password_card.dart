import 'package:flutter/material.dart';
import '../models/password_entry.dart';

typedef EntryCallback = void Function(PasswordEntry entry);

class PasswordCard extends StatelessWidget {
  final PasswordEntry entry;
  final EntryCallback onEdit;
  final EntryCallback onDelete;

  const PasswordCard({
    super.key,
    required this.entry,
    required this.onEdit,
    required this.onDelete,
  });

  @override
  Widget build(BuildContext context) {
    return Card(
      elevation: 3,
      margin: const EdgeInsets.symmetric(vertical: 6, horizontal: 12),
      child: ListTile(
        title: Text(entry.title, style: const TextStyle(fontWeight: FontWeight.bold)),
        subtitle: Text(entry.username),
        trailing: Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            IconButton(
              icon: const Icon(Icons.edit, color: Colors.blue),
              onPressed: () => onEdit(entry),
            ),
            IconButton(
              icon: const Icon(Icons.delete, color: Colors.red),
              onPressed: () => onDelete(entry),
            ),
          ],
        ),
        onTap: () {
          // Optional: show password details
          showDialog(
            context: context,
            builder: (_) => AlertDialog(
              title: Text(entry.title),
              content: Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Username: ${entry.username}'),
                  Text('Password: ${entry.password}'),
                  if (entry.url != null) Text('URL: ${entry.url}'),
                  if (entry.notes != null) Text('Notes: ${entry.notes}'),
                ],
              ),
              actions: [
                TextButton(onPressed: () => Navigator.pop(context), child: const Text('Close')),
              ],
            ),
          );
        },
      ),
    );
  }
}