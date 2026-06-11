import 'admin_auth_service.dart';
import 'api_service.dart';
import '../models/clinica_model.dart';
import '../utils/constants.dart';

class ClinicaService {
  static Future<List<ClinicaModel>> listarAtivas() async {
    final res  = await ApiService.get(ApiConstants.clinicasAtivas);
    final data = res['data'] as List<dynamic>? ?? [];
    return data.map((e) => ClinicaModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  static Future<List<ClinicaModel>> listarTodas() async {
    final adminToken = await AdminAuthService.getAdminToken();
    final res  = await ApiService.get(ApiConstants.clinicas, customToken: adminToken);
    final data = res['data'];
    final items = data is Map ? (data['items'] as List? ?? []) : (data as List? ?? []);
    return items.map((e) => ClinicaModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  static Future<ClinicaModel> criar(CreateClinicaRequest request) async {
    final adminToken = await AdminAuthService.getAdminToken();
    final res = await ApiService.post(
      ApiConstants.clinicas,
      request.toJson(),
      customToken: adminToken,
    );
    return ClinicaModel.fromJson(res['data'] as Map<String, dynamic>);
  }

  static Future<void> remover(String id) async {
    final adminToken = await AdminAuthService.getAdminToken();
    await ApiService.delete(
      ApiConstants.clinicaById(id),
      customToken: adminToken,
    );
  }
}
