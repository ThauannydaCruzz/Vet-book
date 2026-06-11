import 'package:flutter/foundation.dart' show kIsWeb, defaultTargetPlatform, TargetPlatform;

class ApiConstants {
  static String get baseUrl {
    if (kIsWeb) return 'http://localhost:5000';
    if (defaultTargetPlatform == TargetPlatform.android) return 'http://10.0.2.2:5000';
    return 'http://localhost:5000';
  }

  static String get login => '$baseUrl/api/auth/login';
  static String get me    => '$baseUrl/api/auth/me';   // Valida o token atual no servidor

  static String get donos        => '$baseUrl/api/donos';
  static String donoById(String id) => '$baseUrl/api/donos/$id';

  static String get pets              => '$baseUrl/api/pets';
  static String petById(String id)    => '$baseUrl/api/pets/$id';
  static String petsByDono(String donoId) => '$baseUrl/api/pets/dono/$donoId';

  static String get veterinarios         => '$baseUrl/api/veterinarios';
  static String get veterinariosAtivos   => '$baseUrl/api/veterinarios/ativos';
  static String veterinarioById(String id) => '$baseUrl/api/veterinarios/$id';
  static String veterinarioAtivar(String id)   => '$baseUrl/api/veterinarios/$id/ativar';
  static String veterinarioInativar(String id) => '$baseUrl/api/veterinarios/$id/inativar';

  static String get clinicas       => '$baseUrl/api/clinicas';
  static String get clinicasAtivas => '$baseUrl/api/clinicas/ativas';
  static String clinicaById(String id) => '$baseUrl/api/clinicas/$id';

  static String get consultas              => '$baseUrl/api/consultas';
  static String consultaById(String id)   => '$baseUrl/api/consultas/$id';
  static String consultaConfirmar(String id) => '$baseUrl/api/consultas/$id/confirmar';
  static String consultaCancelar(String id)  => '$baseUrl/api/consultas/$id/cancelar';
  static String consultaFinalizar(String id) => '$baseUrl/api/consultas/$id/finalizar';
  static String consultasPorPet(String petId) => '$baseUrl/api/consultas/pet/$petId';
  static String consultasPorVet(String vetId) => '$baseUrl/api/consultas/veterinario/$vetId';
}
