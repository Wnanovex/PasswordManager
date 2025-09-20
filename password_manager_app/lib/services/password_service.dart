import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/password_entry.dart';
import '../utils/api_config.dart';

class PasswordService {
  final String baseUrl = ApiConfig.baseUrl;

  Future<List<PasswordEntry>> getAllEntries() async {
    final response = await http.get(Uri.parse('$baseUrl/api/PasswordEntries/All'));
    if (response.statusCode == 200) {
      List data = jsonDecode(response.body);
      return data.map((e) => PasswordEntry.fromJson(e)).toList();
    } else {
      throw Exception('Failed to fetch password entries');
    }
  }

  Future<PasswordEntry> getEntryById(int id) async {
    final response = await http.get(Uri.parse('$baseUrl/api/PasswordEntries/$id'));
    if (response.statusCode == 200) {
      return PasswordEntry.fromJson(jsonDecode(response.body));
    } else {
      throw Exception('Entry not found');
    }
  }

  Future<PasswordEntry> addEntry(PasswordEntry entry) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/PasswordEntries'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode(entry.toJson()),
    );
    if (response.statusCode == 200 || response.statusCode == 201) {
      return PasswordEntry.fromJson(jsonDecode(response.body));
    } else {
      throw Exception('Error: ${response.statusCode} - ${response.body}');
    }
  }

  Future<void> updateEntry(int id, PasswordEntry entry) async {
    final response = await http.put(
      Uri.parse('$baseUrl/api/PasswordEntries/$id'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode(entry.toJson()),
    );
    if (response.statusCode != 200) {
      throw Exception('Failed to update entry');
    }
  }

  Future<void> deleteEntry(int id) async {
    final response = await http.delete(Uri.parse('$baseUrl/api/PasswordEntries/$id'));
    if (response.statusCode != 200) {
      throw Exception('Failed to delete entry');
    }
  }

  
}