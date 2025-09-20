import 'package:flutter/material.dart';
import '../models/password_entry.dart';
import '../services/password_service.dart';
import '../widgets/password_card.dart';
import 'add_edit_screen.dart';
import 'edit_credentials_screen.dart'; // ✅ Add this import

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  final PasswordService _service = PasswordService();
  List<PasswordEntry> _entries = [];
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _loadEntries();
  }

  void _loadEntries() async {
    try {
      var entries = await _service.getAllEntries();
      setState(() {
        _entries = entries;
        _loading = false;
      });
    } catch (e) {
      setState(() => _loading = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  void _deleteEntry(int id) async {
    try {
      await _service.deleteEntry(id);
      _loadEntries();
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Deleted successfully')),
      );
    } catch (e) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Password Manager'),
        actions: [
          PopupMenuButton<String>(
            icon: Icon(Icons.settings),
            onSelected: (value) {
              if (value == 'edit_credentials') {
                Navigator.push(
                  context,
                  MaterialPageRoute(builder: (_) => EditCredentialsScreen()),
                );
              }
            },
            itemBuilder: (context) => [
              const PopupMenuItem<String>(
                value: 'edit_credentials',
                child: Text('Edit Your Credentials'),
              ),
            ],
          ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView.builder(
              itemCount: _entries.length,
              itemBuilder: (context, index) {
                final entry = _entries[index];
                return PasswordCard(
                  entry: entry,
                  onEdit: (e) {
                    Navigator.push(
                      context,
                      MaterialPageRoute(builder: (_) => AddEditScreen(entry: e)),
                    ).then((_) => _loadEntries());
                  },
                  onDelete: (e) async {
                    _deleteEntry(e.id);
                    _loadEntries();
                  },
                );
              },
            ),
      floatingActionButton: FloatingActionButton(
        child: const Icon(Icons.add),
        onPressed: () {
          Navigator.push(
            context,
            MaterialPageRoute(builder: (_) => const AddEditScreen()),
          ).then((_) => _loadEntries());
        },
      ),
    );
  }
}
