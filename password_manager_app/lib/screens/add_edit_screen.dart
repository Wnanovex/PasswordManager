import 'package:flutter/material.dart';
import '../models/password_entry.dart';
import '../services/password_service.dart';

class AddEditScreen extends StatefulWidget {
  final PasswordEntry? entry;
  const AddEditScreen({super.key, this.entry});

  @override
  State<AddEditScreen> createState() => _AddEditScreenState();
}

class _AddEditScreenState extends State<AddEditScreen> {
  final _formKey = GlobalKey<FormState>();
  final PasswordService _service = PasswordService();

  late TextEditingController _titleController;
  late TextEditingController _usernameController;
  late TextEditingController _passwordController;
  late TextEditingController _urlController;
  late TextEditingController _notesController;

  @override
  void initState() {
    super.initState();
    _titleController = TextEditingController(text: widget.entry?.title ?? '');
    _usernameController = TextEditingController(text: widget.entry?.username ?? '');
    _passwordController = TextEditingController(text: widget.entry?.password ?? '');
    _urlController = TextEditingController(text: widget.entry?.url ?? '');
    _notesController = TextEditingController(text: widget.entry?.notes ?? '');
  }

  void _saveEntry() async {
    if (!_formKey.currentState!.validate()) return;

    final entry = PasswordEntry(
      id: 0,
      title: _titleController.text,
      username: _usernameController.text,
      password: _passwordController.text,
      url: _urlController.text,
      notes: _notesController.text,
    );

    try {
      if (widget.entry == null) {
        await _service.addEntry(entry);
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Added successfully')));
      } else {
        await _service.updateEntry(widget.entry!.id, entry);
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Updated successfully')));
      }
      Navigator.pop(context);
    } catch (e) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(e.toString())));
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text(widget.entry == null ? 'Add Password' : 'Edit Password')),
      body: Padding(
        padding: const EdgeInsets.all(25.0),
        child: Form(
          key: _formKey,
          child: ListView(
            children: [
              TextFormField(controller: _titleController, decoration: const InputDecoration(labelText: 'Title'), validator: (v) => v!.isEmpty ? 'Required' : null),
              const SizedBox(height: 30),
              TextFormField(controller: _usernameController, decoration: const InputDecoration(labelText: 'Username'), validator: (v) => v!.isEmpty ? 'Required' : null),
              const SizedBox(height: 30),
              TextFormField(controller: _passwordController, decoration: const InputDecoration(labelText: 'Password'), validator: (v) => v!.isEmpty ? 'Required' : null),
              const SizedBox(height: 30),
              TextFormField(controller: _urlController, decoration: const InputDecoration(labelText: 'URL')),
              const SizedBox(height: 30),
              TextFormField(controller: _notesController, decoration: const InputDecoration(labelText: 'Notes')),
              const SizedBox(height: 30),
              ElevatedButton(onPressed: _saveEntry, child: const Text('Save')),
            ],
          ),
        ),
      ),
    );
  }
}