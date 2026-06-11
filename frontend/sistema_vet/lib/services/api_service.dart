import 'dart:convert';
import 'dart:io';
import 'package:http/http.dart' as http;
import 'auth_service.dart';

class ApiException implements Exception {
  final String message;
  final int? statusCode;
  ApiException(this.message, {this.statusCode});

  @override
  String toString() => message;
}

class ApiService {
  static Future<Map<String, dynamic>> get(
    String url, {
    bool auth = true,
    String? customToken,
  }) async {
    try {
      final headers = await _headers(auth: auth, customToken: customToken);
      final response = await http.get(Uri.parse(url), headers: headers);
      return _parse(response);
    } on SocketException {
      throw ApiException('Sem conexao com o servidor. Verifique se o backend esta rodando.');
    } on http.ClientException {
      throw ApiException('Nao foi possivel conectar ao servidor. Tente novamente.');
    }
  }

  static Future<Map<String, dynamic>> post(
    String url,
    Map<String, dynamic> body, {
    bool auth = true,
    String? customToken,
  }) async {
    try {
      final headers = await _headers(auth: auth, customToken: customToken);
      final response = await http.post(
        Uri.parse(url),
        headers: headers,
        body: jsonEncode(body),
      );
      return _parse(response);
    } on SocketException {
      throw ApiException('Sem conexao com o servidor. Verifique se o backend esta rodando.');
    } on http.ClientException {
      throw ApiException('Nao foi possivel conectar ao servidor. Tente novamente.');
    }
  }

  static Future<Map<String, dynamic>> put(
    String url,
    Map<String, dynamic> body, {
    bool auth = true,
    String? customToken,
  }) async {
    try {
      final headers = await _headers(auth: auth, customToken: customToken);
      final response = await http.put(
        Uri.parse(url),
        headers: headers,
        body: jsonEncode(body),
      );
      return _parse(response);
    } on SocketException {
      throw ApiException('Sem conexao com o servidor. Verifique se o backend esta rodando.');
    } on http.ClientException {
      throw ApiException('Nao foi possivel conectar ao servidor. Tente novamente.');
    }
  }

  static Future<Map<String, dynamic>> patch(
    String url, {
    Map<String, dynamic>? body,
    bool auth = true,
    String? customToken,
  }) async {
    try {
      final headers = await _headers(auth: auth, customToken: customToken);
      final response = await http.patch(
        Uri.parse(url),
        headers: headers,
        body: body != null ? jsonEncode(body) : null,
      );
      return _parse(response);
    } on SocketException {
      throw ApiException('Sem conexao com o servidor. Verifique se o backend esta rodando.');
    } on http.ClientException {
      throw ApiException('Nao foi possivel conectar ao servidor. Tente novamente.');
    }
  }

  static Future<Map<String, dynamic>> delete(
    String url, {
    bool auth = true,
    String? customToken,
  }) async {
    try {
      final headers = await _headers(auth: auth, customToken: customToken);
      final response = await http.delete(Uri.parse(url), headers: headers);
      return _parse(response);
    } on SocketException {
      throw ApiException('Sem conexao com o servidor. Verifique se o backend esta rodando.');
    } on http.ClientException {
      throw ApiException('Nao foi possivel conectar ao servidor. Tente novamente.');
    }
  }

  static Future<Map<String, String>> _headers({
    bool auth = true,
    String? customToken,
  }) async {
    final h = <String, String>{
      'Content-Type': 'application/json',
      'Accept':       'application/json',
    };
    if (auth) {
      final token = customToken ?? await AuthService.getToken();
      if (token != null) h['Authorization'] = 'Bearer $token';
    }
    return h;
  }

  static Map<String, dynamic> _parse(http.Response response) {
    Map<String, dynamic> body;
    try {
      body = jsonDecode(response.body) as Map<String, dynamic>;
    } catch (_) {
      throw ApiException('Resposta invalida do servidor.',
          statusCode: response.statusCode);
    }

    if (response.statusCode >= 200 && response.statusCode < 300) {
      return body;
    }

    final msg = body['message'] as String? ??
        body['title'] as String? ??
        'Erro ${response.statusCode}';

    if (response.statusCode == 401) {
      final bodyMsg = body['message'] as String?;
      final exMsg = (bodyMsg != null && bodyMsg.isNotEmpty)
          ? bodyMsg
          : 'Sessao expirada. Faca login novamente.';
      throw ApiException(exMsg, statusCode: 401);
    }
    if (response.statusCode == 403) {
      throw ApiException('Acesso nao autorizado.', statusCode: 403);
    }
    throw ApiException(msg, statusCode: response.statusCode);
  }
}
