import 'package:shared_preferences/shared_preferences.dart';
import 'api_service.dart';
import '../utils/constants.dart';

class AuthService {
  static const _keyToken   = 'jwt_token';
  static const _keyUsuario = 'usuario';
  static const _keyRole    = 'role';
  static const _keyDonoId  = 'dono_id';

  static Future<void> loginDono(String cpf, String senha) async {
    final Map<String, dynamic> res;
    try {
      res = await ApiService.post(
        ApiConstants.login,
        {'usuario': cpf, 'senha': senha},
        auth: false, // Login não precisa de token — ainda não temos um
      );
    } on ApiException catch (e) {
      if (e.statusCode == 401) {
        throw ApiException('CPF ou senha incorretos. Verifique seus dados.');
      }
      rethrow;
    }

    final data   = res['data'] as Map<String, dynamic>?;
    final token  = data?['token']  as String?;
    final role   = (data?['role']  as String?) ?? '';
    final userId = data?['userId'] as String?;

    if (token == null || token.isEmpty) {
      throw ApiException('Token nao retornado pelo servidor.');
    }

    if (role != 'Dono') {
      throw ApiException('Use o painel admin para entrar como administrador.');
    }

    final prefs = await SharedPreferences.getInstance();
    await prefs.setString(_keyToken,   token);
    await prefs.setString(_keyUsuario, (data?['usuario'] as String?) ?? cpf);
    await prefs.setString(_keyRole,    role);
    if (userId != null && userId.isNotEmpty) {
      await prefs.setString(_keyDonoId, userId);
    } else {
      await prefs.remove(_keyDonoId);
    }
  }

  static Future<void> logout() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove(_keyToken);
    await prefs.remove(_keyUsuario);
    await prefs.remove(_keyRole);
    await prefs.remove(_keyDonoId);
  }

  static Future<bool> isLoggedIn() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyToken) != null;
  }

  static Future<String?> getToken() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyToken);
  }

  static Future<String?> getUsuario() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyUsuario);
  }

  static Future<String?> getRole() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyRole);
  }

  static Future<String?> getDonoId() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyDonoId);
  }

  static Future<bool> isDono() async => (await getRole()) == 'Dono';

  static Future<bool> validarToken() async {
    try {
      await ApiService.get(ApiConstants.me);
      return true;
    } catch (_) {
      await logout();
      return false;
    }
  }
}
