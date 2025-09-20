import 'dart:convert';
import 'package:http/http.dart' as http;
import '/models/user.dart';
import '../utils/api_config.dart';

class UserService {
  final String baseUrl = ApiConfig.baseUrl;

  Future<bool> updateUserCredentials(int id, User userCredentials) async {
    final response = await http.put(
      Uri.parse('$baseUrl/api/Users/$id'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode(userCredentials.toJson()),
    );

    return response.statusCode == 200;
  }

  Future<bool> login(String username, String password) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/Users/Authentication'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'username': username, 'password': password}),
    );

    if (response.statusCode == 200) {
      return true; // later you can store token here
    } else if (response.statusCode == 401) {
      return false;
    } else {
      throw Exception('Failed to login: ${response.body}');
    }
  }

  Future<bool> isUsingDefaultCredentials() async {
    final response = await http.get(Uri.parse('$baseUrl/api/Users/IsAuthenticationWithDefaultCredentials'));

    if (response.statusCode == 200) {
      return true;
    } else if (response.statusCode == 404) {
      return false;
    } else {
      throw Exception('Failed to check default credentials');
    }
  }
}
