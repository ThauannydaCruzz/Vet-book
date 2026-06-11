import 'package:shared_preferences/shared_preferences.dart';
import 'api_service.dart';
import '../utils/constants.dart';

class AdminAuthService {
  static const _keyAdminToken = 'admin_jwt_token';
  static const _keyAdminUser  = 'admin_usuario';

  static Future<void> loginAdmin(String usuario, String senha) async {
    final res = await ApiService.post(
      ApiConstants.login,
      {'usuario': usuario, 'senha': senha},
      auth: false, // Login sem token — ainda não temos um
    );

    final data  = res['data'] as Map<String, dynamic>?;
    final token = data?['token'] as String?;
    final role  = data?['role']  as String?;

    if (token == null) throw ApiException('Token nao retornado.');

    if (role != 'Admin') {
      throw ApiException('Acesso negado. Use credenciais de administrador.');
    }

    final prefs = await SharedPreferences.getInstance();
    await prefs.setString(_keyAdminToken, token);
    await prefs.setString(_keyAdminUser,  data?['usuario'] as String? ?? usuario);
  }

  static Future<void> logoutAdmin() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove(_keyAdminToken);
    await prefs.remove(_keyAdminUser);
  }

  static Future<bool> isAdminLoggedIn() async {
    final prefs = await SharedPreferences.getInstance();
    final token = prefs.getString(_keyAdminToken);

    if (token == null) return false;

    try {
      await ApiService.get(ApiConstants.me, customToken: token);
      return true;
    } catch (_) {
      await prefs.remove(_keyAdminToken);
      await prefs.remove(_keyAdminUser);
      return false;
    }
  }

  static Future<String?> getAdminToken() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyAdminToken);
  }

  static Future<String?> getAdminUsuario() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString(_keyAdminUser);
  }
}
