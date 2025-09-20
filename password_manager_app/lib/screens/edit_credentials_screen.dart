import 'package:flutter/material.dart';
import '/models/user.dart';
import '../services/user_service.dart';

class EditCredentialsScreen extends StatefulWidget {
  final bool fromLogin;

  const EditCredentialsScreen({super.key, this.fromLogin = false}); // default = false

  @override
  _EditCredentialsScreenState createState() => _EditCredentialsScreenState();
}

class _EditCredentialsScreenState extends State<EditCredentialsScreen> {
  final UserService _service = UserService();
  final _formKey = GlobalKey<FormState>();
  String username = '';
  String newPassword = '';
  String confirmPassword = '';
  bool isLoading = false;

  void _save() async {
    if (!_formKey.currentState!.validate()) return;

    if (newPassword != confirmPassword) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Passwords do not match')),
      );
      return;
    }

    setState(() => isLoading = true);

    final user = User(
      id: 0,
      username: username,
      password: newPassword,
    );

    final success = await _service.updateUserCredentials(1, user);

    setState(() => isLoading = false);

    if (success) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Credentials updated successfully')),
      );

      if (widget.fromLogin) {
        // If user came from login screen, navigate to home
        Navigator.pushReplacementNamed(context, '/home');
      } else {
        // If user came from settings, just go back
        Navigator.pop(context);
      }    
    } else {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Failed to update credentials')),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Edit Your Credentials')),
      body: Padding(
        padding: const EdgeInsets.all(25.0),
        child: Form(
          key: _formKey,
          child: ListView(
            children: [
              TextFormField(
                decoration: InputDecoration(labelText: 'Username'),
                onChanged: (val) => username = val,
                validator: (val) =>
                    val == null || val.isEmpty ? 'Enter username' : null,
              ),
              SizedBox(height: 30),
              TextFormField(
                decoration: InputDecoration(labelText: 'New Password'),
                obscureText: true,
                onChanged: (val) => newPassword = val,
                validator: (val) => val == null || val.length < 6
                    ? 'Password too short'
                    : null,
              ),
              SizedBox(height: 30),
              TextFormField(
                decoration: InputDecoration(labelText: 'Confirm Password'),
                obscureText: true,
                onChanged: (val) => confirmPassword = val,
                validator: (val) =>
                    val == null || val.isEmpty ? 'Confirm password' : null,
              ),
              SizedBox(height: 30),
              isLoading
                  ? CircularProgressIndicator()
                  : ElevatedButton(
                      onPressed: _save,
                      child: Text('Save'),
                    ),
            ],
          ),
        ),
      ),
    );
  }
}
