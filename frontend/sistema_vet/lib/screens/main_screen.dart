import 'package:flutter/material.dart';
import '../utils/app_colors.dart';
import '../widgets/custom_header.dart';
import '../widgets/custom_navbar.dart';
import 'main/inicio_page.dart';
import 'main/meus_pets_page.dart';
import 'main/consultas_page.dart';
import 'main/perfil_page.dart';
import 'main/adm_page.dart';

class MainScreen extends StatefulWidget {
  const MainScreen({super.key});

  @override
  State<MainScreen> createState() => _MainScreenState();
}

class _MainScreenState extends State<MainScreen> {
  int _selectedIndex = 0;

  final _consultasRefresh = ChangeNotifier();

  void _onTabSelected(int i) {
    if (i == 2) _consultasRefresh.notifyListeners();
    setState(() => _selectedIndex = i);
  }

  @override
  void dispose() {
    _consultasRefresh.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final pages = [
      InicioPage(
        onStartBooking: () {},
        onConsultaAgendada: () => _consultasRefresh.notifyListeners(),
      ),
      const MeusPetsPage(),
      ConsultasPage(refreshNotifier: _consultasRefresh),
      const PerfilPage(),
      const AdmPage(),
    ];

    return Scaffold(
      backgroundColor: AppColors.surface,
      body: SafeArea(
        child: Column(
          children: [
            const CustomHeader(),
            Expanded(
              child: IndexedStack(
                index: _selectedIndex,
                children: pages,
              ),
            ),
          ],
        ),
      ),
      bottomNavigationBar: CustomBottomNavigationBar(
        selectedIndex: _selectedIndex,
        onTabSelected: _onTabSelected,
      ),
    );
  }
}
