import 'package:flutter/material.dart';

class ActionButtons extends StatelessWidget {
  final VoidCallback onSave;
  final VoidCallback? onCancel;

  const ActionButtons({super.key, required this.onSave, this.onCancel});

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        Expanded(
          child: ElevatedButton(
            onPressed: onSave,
            child: const Text('Save'),
          ),
        ),
        const SizedBox(width: 10),
        if (onCancel != null)
          Expanded(
            child: OutlinedButton(
              onPressed: onCancel,
              child: const Text('Cancel'),
            ),
          ),
      ],
    );
  }
}