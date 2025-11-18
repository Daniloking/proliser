using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace proliser.Models;

public partial class ProliserDbContext : DbContext
{
    public ProliserDbContext()
    {
    }

    public ProliserDbContext(DbContextOptions<ProliserDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccessAlmacene> AccessAlmacenes { get; set; }

    public virtual DbSet<AccessAlmacenesMov> AccessAlmacenesMovs { get; set; }

    public virtual DbSet<AccessAlmacenesStockCentral> AccessAlmacenesStockCentrals { get; set; }

    public virtual DbSet<AccessAlmacenesStockCo> AccessAlmacenesStockCos { get; set; }

    public virtual DbSet<AccessAlmacenesStockIf> AccessAlmacenesStockIfs { get; set; }

    public virtual DbSet<AccessAlmacenesStockMe> AccessAlmacenesStockMes { get; set; }

    public virtual DbSet<AccessAlmacenesStockMy> AccessAlmacenesStockMies { get; set; }

    public virtual DbSet<AccessAlmacenesStockNt> AccessAlmacenesStockNts { get; set; }

    public virtual DbSet<AccessAlmacenesStockPp> AccessAlmacenesStockPps { get; set; }

    public virtual DbSet<AccessAlmacenesStockW> AccessAlmacenesStockWs { get; set; }

    public virtual DbSet<AccessAlmacenesStockX> AccessAlmacenesStockXs { get; set; }

    public virtual DbSet<AccessAlmacenesStockXj> AccessAlmacenesStockXjs { get; set; }

    public virtual DbSet<AccessAlmacenesStockYt> AccessAlmacenesStockYts { get; set; }

    public virtual DbSet<AccessAlmacenesStockYz> AccessAlmacenesStockYzs { get; set; }

    public virtual DbSet<AccessCliente> AccessClientes { get; set; }

    public virtual DbSet<AccessClientesContacto> AccessClientesContactos { get; set; }

    public virtual DbSet<AccessEmpleado> AccessEmpleados { get; set; }

    public virtual DbSet<AccessFactura> AccessFacturas { get; set; }

    public virtual DbSet<AccessFacturaProducto> AccessFacturaProductos { get; set; }

    public virtual DbSet<AccessFacturaProductosDetalle> AccessFacturaProductosDetalles { get; set; }

    public virtual DbSet<AccessFacturasRecibida> AccessFacturasRecibidas { get; set; }

    public virtual DbSet<AccessFechaFactura> AccessFechaFacturas { get; set; }

    public virtual DbSet<AccessMantenimiento> AccessMantenimientos { get; set; }

    public virtual DbSet<AccessPresupuesto> AccessPresupuestos { get; set; }

    public virtual DbSet<AccessPresupuestosPartida> AccessPresupuestosPartidas { get; set; }

    public virtual DbSet<AccessPropietario> AccessPropietarios { get; set; }

    public virtual DbSet<AccessServicio> AccessServicios { get; set; }

    public virtual DbSet<AccessServiciosDetalle> AccessServiciosDetalles { get; set; }

    public virtual DbSet<AjustesFactAnticipadum> AjustesFactAnticipada { get; set; }

    public virtual DbSet<AjustesFrec> AjustesFrecs { get; set; }

    public virtual DbSet<AjustesHorasParte> AjustesHorasPartes { get; set; }

    public virtual DbSet<AjustesMovPp> AjustesMovPps { get; set; }

    public virtual DbSet<AjustesPartesPp> AjustesPartesPps { get; set; }

    public virtual DbSet<AjustesPc> AjustesPcs { get; set; }

    public virtual DbSet<AjustesPi> AjustesPis { get; set; }

    public virtual DbSet<AjustesSsMm> AjustesSsMms { get; set; }

    public virtual DbSet<AjustesUnionUltFacPc> AjustesUnionUltFacPcs { get; set; }

    public virtual DbSet<AjustesUnionUltFraFrec> AjustesUnionUltFraFrecs { get; set; }

    public virtual DbSet<AjustesUnionUltFraPi> AjustesUnionUltFraPis { get; set; }

    public virtual DbSet<AjustesUnionUltFraProd> AjustesUnionUltFraProds { get; set; }

    public virtual DbSet<AntiguotFactuasApuntesComentario> AntiguotFactuasApuntesComentarios { get; set; }

    public virtual DbSet<AntiguotFactura> AntiguotFacturas { get; set; }

    public virtual DbSet<AntiguotFacturasLinea> AntiguotFacturasLineas { get; set; }

    public virtual DbSet<AntiguotFacturasNumero> AntiguotFacturasNumeros { get; set; }

    public virtual DbSet<AntiguotFacturasPartida> AntiguotFacturasPartidas { get; set; }

    public virtual DbSet<CalendarioCobro> CalendarioCobros { get; set; }

    public virtual DbSet<CmsAliases4> CmsAliases4s { get; set; }

    public virtual DbSet<CmsIdNumbers4> CmsIdNumbers4s { get; set; }

    public virtual DbSet<CmsInfoObjects4> CmsInfoObjects4s { get; set; }

    public virtual DbSet<CmsRelations4> CmsRelations4s { get; set; }

    public virtual DbSet<CmsVersionInfo> CmsVersionInfos { get; set; }

    public virtual DbSet<ControlAlmacenAgru> ControlAlmacenAgrus { get; set; }

    public virtual DbSet<DireccionesGeo> DireccionesGeos { get; set; }

    public virtual DbSet<DireccionesGeopresup> DireccionesGeopresups { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<FactPendientesSoloRetencion> FactPendientesSoloRetencions { get; set; }

    public virtual DbSet<FacturacionDePintada> FacturacionDePintadas { get; set; }

    public virtual DbSet<FormasPago> FormasPagos { get; set; }

    public virtual DbSet<FraRecMargenBruto> FraRecMargenBrutos { get; set; }

    public virtual DbSet<HorasDeUnServicio> HorasDeUnServicios { get; set; }

    public virtual DbSet<HorasExtra> HorasExtras { get; set; }

    public virtual DbSet<HorasExtrasFinal> HorasExtrasFinals { get; set; }

    public virtual DbSet<ImpServiciosproteccion> ImpServiciosproteccions { get; set; }

    public virtual DbSet<ImpTiposmantenimiento> ImpTiposmantenimientos { get; set; }

    public virtual DbSet<ImportePartidasSer> ImportePartidasSers { get; set; }

    public virtual DbSet<InformeAjustesDepartamento> InformeAjustesDepartamentos { get; set; }

    public virtual DbSet<InformespublicidadRatio> InformespublicidadRatios { get; set; }

    public virtual DbSet<InventarioA31012023> InventarioA31012023s { get; set; }

    public virtual DbSet<InventarioMovTotal> InventarioMovTotals { get; set; }

    public virtual DbSet<JorgePrueba> JorgePruebas { get; set; }

    public virtual DbSet<Listassmm> Listassmms { get; set; }

    public virtual DbSet<Listum> Lista { get; set; }

    public virtual DbSet<MargenRecibidasPrueba> MargenRecibidasPruebas { get; set; }

    public virtual DbSet<MmObrasAbierta> MmObrasAbiertas { get; set; }

    public virtual DbSet<NuriaSsptesTerminar> NuriaSsptesTerminars { get; set; }

    public virtual DbSet<ObrasAbiertasCostesFacturado> ObrasAbiertasCostesFacturados { get; set; }

    public virtual DbSet<ObrasAbiertasCostesNoFact> ObrasAbiertasCostesNoFacts { get; set; }

    public virtual DbSet<ObrasCosteHora> ObrasCosteHoras { get; set; }

    public virtual DbSet<ObrasCosteProducto> ObrasCosteProductos { get; set; }

    public virtual DbSet<ObrasCosteSub> ObrasCosteSubs { get; set; }

    public virtual DbSet<ObrasCostesFactHora> ObrasCostesFactHoras { get; set; }

    public virtual DbSet<ObrasCostesFactProducto> ObrasCostesFactProductos { get; set; }

    public virtual DbSet<ObrasCostesFactSub> ObrasCostesFactSubs { get; set; }

    public virtual DbSet<PartesC> PartesCs { get; set; }

    public virtual DbSet<PartesI> PartesIs { get; set; }

    public virtual DbSet<Presto> Prestos { get; set; }

    public virtual DbSet<PrestoC1> PrestoC1s { get; set; }

    public virtual DbSet<PrestoC2> PrestoC2s { get; set; }

    public virtual DbSet<PrestoC3> PrestoC3s { get; set; }

    public virtual DbSet<PrestoFinal> PrestoFinals { get; set; }

    public virtual DbSet<PruebaSsCUltFra> PruebaSsCUltFras { get; set; }

    public virtual DbSet<Result> Results { get; set; }

    public virtual DbSet<Resultados3> Resultados3s { get; set; }

    public virtual DbSet<Saldo4301> Saldo4301s { get; set; }

    public virtual DbSet<Saldo4302> Saldo4302s { get; set; }

    public virtual DbSet<Saldo430P> Saldo430Ps { get; set; }

    public virtual DbSet<Saldo430P2> Saldo430P2s { get; set; }

    public virtual DbSet<ServiciosMantenimiento> ServiciosMantenimientos { get; set; }

    public virtual DbSet<ServiciosRp> ServiciosRps { get; set; }

    public virtual DbSet<Ss20000> Ss20000s { get; set; }

    public virtual DbSet<SsObrasAbierta> SsObrasAbiertas { get; set; }

    public virtual DbSet<SsmmObrasAbierta> SsmmObrasAbiertas { get; set; }

    public virtual DbSet<TActividadesPrecio> TActividadesPrecios { get; set; }

    public virtual DbSet<TAlmacenMovimiento> TAlmacenMovimientos { get; set; }

    public virtual DbSet<TAlmacene> TAlmacenes { get; set; }

    public virtual DbSet<TCliente> TClientes { get; set; }

    public virtual DbSet<TClientesCodigo> TClientesCodigos { get; set; }

    public virtual DbSet<TClientesContacto> TClientesContactos { get; set; }

    public virtual DbSet<TClientesDescuento> TClientesDescuentos { get; set; }

    public virtual DbSet<TClientesDireccione> TClientesDirecciones { get; set; }

    public virtual DbSet<TClientesEstado> TClientesEstados { get; set; }

    public virtual DbSet<TClientesFormasPago> TClientesFormasPagos { get; set; }

    public virtual DbSet<TClientesTipo> TClientesTipos { get; set; }

    public virtual DbSet<TCombinacion> TCombinacions { get; set; }

    public virtual DbSet<TContrato> TContratos { get; set; }

    public virtual DbSet<TContratosSql> TContratosSqls { get; set; }

    public virtual DbSet<TControlAlmacen> TControlAlmacens { get; set; }

    public virtual DbSet<TCostesGastosDepartamento> TCostesGastosDepartamentos { get; set; }

    public virtual DbSet<TCostesGastosGenerale> TCostesGastosGenerales { get; set; }

    public virtual DbSet<TDepartamento> TDepartamentos { get; set; }

    public virtual DbSet<TDepartamentosTurno> TDepartamentosTurnos { get; set; }

    public virtual DbSet<TDossier> TDossiers { get; set; }

    public virtual DbSet<TEmpleado> TEmpleados { get; set; }

    public virtual DbSet<TEmpleadosCoste> TEmpleadosCostes { get; set; }

    public virtual DbSet<TEpi> TEpis { get; set; }

    public virtual DbSet<TEtiqueta> TEtiquetas { get; set; }

    public virtual DbSet<TEvento> TEventos { get; set; }

    public virtual DbSet<TEventosHistorial> TEventosHistorials { get; set; }

    public virtual DbSet<TFacturasProducto> TFacturasProductos { get; set; }

    public virtual DbSet<TFacturasProductosLinea> TFacturasProductosLineas { get; set; }

    public virtual DbSet<TFacturasRecibida> TFacturasRecibidas { get; set; }

    public virtual DbSet<TFacturasRecibidasImpuesto> TFacturasRecibidasImpuestos { get; set; }

    public virtual DbSet<TFacturasRecibidasLinea> TFacturasRecibidasLineas { get; set; }

    public virtual DbSet<TFacturasServicio> TFacturasServicios { get; set; }

    public virtual DbSet<TFacturasServiciosApunte> TFacturasServiciosApuntes { get; set; }

    public virtual DbSet<TFacturasServiciosComentario> TFacturasServiciosComentarios { get; set; }

    public virtual DbSet<TFacturasServiciosHijo> TFacturasServiciosHijos { get; set; }

    public virtual DbSet<TFacturasServiciosImpago> TFacturasServiciosImpagos { get; set; }

    public virtual DbSet<TFacturasServiciosLinea> TFacturasServiciosLineas { get; set; }

    public virtual DbSet<TFoto> TFotos { get; set; }

    public virtual DbSet<THistoricoPrestoSql> THistoricoPrestoSqls { get; set; }

    public virtual DbSet<THistoricoPrestoSqlOld> THistoricoPrestoSqlOlds { get; set; }

    public virtual DbSet<THistoricoPrestoSqlOld1103> THistoricoPrestoSqlOld1103s { get; set; }

    public virtual DbSet<THistoricoPrestoSqlmal> THistoricoPrestoSqlmals { get; set; }

    public virtual DbSet<TMantenimiento> TMantenimientos { get; set; }

    public virtual DbSet<TMaterialSeguridad> TMaterialSeguridads { get; set; }

    public virtual DbSet<TMaterialSeguridadMovimiento> TMaterialSeguridadMovimientos { get; set; }

    public virtual DbSet<TMotivosDenegado> TMotivosDenegados { get; set; }

    public virtual DbSet<TMotivosDevolucion> TMotivosDevolucions { get; set; }

    public virtual DbSet<TOpcionesAvisoPresupuesto> TOpcionesAvisoPresupuestos { get; set; }

    public virtual DbSet<TParametro> TParametros { get; set; }

    public virtual DbSet<TParametrosAplicacion> TParametrosAplicacions { get; set; }

    public virtual DbSet<TParteIServiciosFecha> TParteIServiciosFechas { get; set; }

    public virtual DbSet<TParteIcontrolHora> TParteIcontrolHoras { get; set; }

    public virtual DbSet<TPartesIndividuale> TPartesIndividuales { get; set; }

    public virtual DbSet<TPartesIservicio> TPartesIservicios { get; set; }

    public virtual DbSet<TPartesPmempleado> TPartesPmempleados { get; set; }

    public virtual DbSet<TPartesPmservicio> TPartesPmservicios { get; set; }

    public virtual DbSet<TPartesPmservicioProducto> TPartesPmservicioProductos { get; set; }

    public virtual DbSet<TPartesPorMatricula> TPartesPorMatriculas { get; set; }

    public virtual DbSet<TPartida> TPartidas { get; set; }

    public virtual DbSet<TPartidasDepartamento> TPartidasDepartamentos { get; set; }

    public virtual DbSet<TPerfile> TPerfiles { get; set; }

    public virtual DbSet<TPresupuesto> TPresupuestos { get; set; }

    public virtual DbSet<TPresupuestosCapitulo> TPresupuestosCapitulos { get; set; }

    public virtual DbSet<TPresupuestosContacto> TPresupuestosContactos { get; set; }

    public virtual DbSet<TPresupuestosLcomentario> TPresupuestosLcomentarios { get; set; }

    public virtual DbSet<TPresupuestosLpartida> TPresupuestosLpartidas { get; set; }

    public virtual DbSet<TProducto> TProductos { get; set; }

    public virtual DbSet<TProductosCompra> TProductosCompras { get; set; }

    public virtual DbSet<TProductosGama> TProductosGamas { get; set; }

    public virtual DbSet<TProductosVentum> TProductosVenta { get; set; }

    public virtual DbSet<TPropietario> TPropietarios { get; set; }

    public virtual DbSet<TProveedore> TProveedores { get; set; }

    public virtual DbSet<TProveedoresContacto> TProveedoresContactos { get; set; }

    public virtual DbSet<TProveedoresDireccione> TProveedoresDirecciones { get; set; }

    public virtual DbSet<TProveedoresEstado> TProveedoresEstados { get; set; }

    public virtual DbSet<TProveedoresFormasPago> TProveedoresFormasPagos { get; set; }

    public virtual DbSet<TSeguridadAcceso> TSeguridadAccesos { get; set; }

    public virtual DbSet<TSeguridadAplicacion> TSeguridadAplicacions { get; set; }

    public virtual DbSet<TSeguridadPerfilesAcceso> TSeguridadPerfilesAccesos { get; set; }

    public virtual DbSet<TSer> TSers { get; set; }

    public virtual DbSet<TSerTiposer> TSerTiposers { get; set; }

    public virtual DbSet<TSeriesFactura> TSeriesFacturas { get; set; }

    public virtual DbSet<TServicio> TServicios { get; set; }

    public virtual DbSet<TablaPresto> TablaPrestos { get; set; }

    public virtual DbSet<TcActividade> TcActividades { get; set; }

    public virtual DbSet<TcActividadesDepartamento> TcActividadesDepartamentos { get; set; }

    public virtual DbSet<TcActividadesGrupo> TcActividadesGrupos { get; set; }

    public virtual DbSet<TcActividadesPrecio> TcActividadesPrecios { get; set; }

    public virtual DbSet<TcActividadesSubgrupo> TcActividadesSubgrupos { get; set; }

    public virtual DbSet<TcBic> TcBics { get; set; }

    public virtual DbSet<TcCuentasGasto> TcCuentasGastos { get; set; }

    public virtual DbSet<TcCuentasIngreso> TcCuentasIngresos { get; set; }

    public virtual DbSet<TcFacturasRetraso> TcFacturasRetrasos { get; set; }

    public virtual DbSet<TcFestividade> TcFestividades { get; set; }

    public virtual DbSet<TcIdioma> TcIdiomas { get; set; }

    public virtual DbSet<TcNumero> TcNumeros { get; set; }

    public virtual DbSet<TcPaise> TcPaises { get; set; }

    public virtual DbSet<TcPidefactura> TcPidefacturas { get; set; }

    public virtual DbSet<TcPidefoto> TcPidefotos { get; set; }

    public virtual DbSet<TcProvincia> TcProvincias { get; set; }

    public virtual DbSet<TcTexto> TcTextos { get; set; }

    public virtual DbSet<TcTiemposFacturacion> TcTiemposFacturacions { get; set; }

    public virtual DbSet<TcTipoPago> TcTipoPagos { get; set; }

    public virtual DbSet<TcTiposContrato> TcTiposContratos { get; set; }

    public virtual DbSet<TcTiposCuentasGasto> TcTiposCuentasGastos { get; set; }

    public virtual DbSet<TcTiposFactura> TcTiposFacturas { get; set; }

    public virtual DbSet<TcTiposImpuesto> TcTiposImpuestos { get; set; }

    public virtual DbSet<TcTiposIva> TcTiposIvas { get; set; }

    public virtual DbSet<TcTiposLlamadum> TcTiposLlamada { get; set; }

    public virtual DbSet<TcTiposMantenimiento> TcTiposMantenimientos { get; set; }

    public virtual DbSet<TcTiposProveedor> TcTiposProveedors { get; set; }

    public virtual DbSet<TcTiposServicio> TcTiposServicios { get; set; }

    public virtual DbSet<TcTiposUnidade> TcTiposUnidades { get; set; }

    public virtual DbSet<TcTiposVium> TcTiposVia { get; set; }

    public virtual DbSet<TmpCalendarioInforme> TmpCalendarioInformes { get; set; }

    public virtual DbSet<TmpCalendarioInformesAux> TmpCalendarioInformesAuxes { get; set; }

    public virtual DbSet<TmpCartaMaterialSeguridad> TmpCartaMaterialSeguridads { get; set; }

    public virtual DbSet<TmpCartaOtroMaterial> TmpCartaOtroMaterials { get; set; }

    public virtual DbSet<TmpCartaTodosMaterial> TmpCartaTodosMaterials { get; set; }

    public virtual DbSet<TmpComprasVentasInf> TmpComprasVentasInfs { get; set; }

    public virtual DbSet<TmpCoste> TmpCostes { get; set; }

    public virtual DbSet<TmpCostesDpto> TmpCostesDptos { get; set; }

    public virtual DbSet<TmpCostesMostrarhorasEmpleado> TmpCostesMostrarhorasEmpleados { get; set; }

    public virtual DbSet<TmpCostesOrden> TmpCostesOrdens { get; set; }

    public virtual DbSet<TmpCostesmostrarProducto> TmpCostesmostrarProductos { get; set; }

    public virtual DbSet<TmpHora> TmpHoras { get; set; }

    public virtual DbSet<TmpPedido> TmpPedidos { get; set; }

    public virtual DbSet<TmpPedidoFurgonetum> TmpPedidoFurgoneta { get; set; }

    public virtual DbSet<TmpServiciosImpCodigoCliente> TmpServiciosImpCodigoClientes { get; set; }

    public virtual DbSet<TmpStockProducto> TmpStockProductos { get; set; }

    public virtual DbSet<TmpinformespublicidadPto> TmpinformespublicidadPtos { get; set; }

    public virtual DbSet<TmpinformespublicidadRatio> TmpinformespublicidadRatios { get; set; }

    public virtual DbSet<UltFra> UltFras { get; set; }

    public virtual DbSet<UnionSmMargen> UnionSmMargens { get; set; }

    public virtual DbSet<UnionSmMargen2> UnionSmMargen2s { get; set; }

    public virtual DbSet<VFacturasServicio> VFacturasServicios { get; set; }

    public virtual DbSet<View1PruebaAjuste> View1PruebaAjustes { get; set; }

    public virtual DbSet<ViewControlSerMan> ViewControlSerMen { get; set; }

    public virtual DbSet<VisadosFactEmNormal> VisadosFactEmNormals { get; set; }

    public virtual DbSet<VisadosFactEmOrigen> VisadosFactEmOrigens { get; set; }

    public virtual DbSet<VisadosFactEmitida> VisadosFactEmitidas { get; set; }

    public virtual DbSet<VisadosFactRec> VisadosFactRecs { get; set; }

    public virtual DbSet<VisadosFactRec2> VisadosFactRec2s { get; set; }

    public virtual DbSet<VisadosFactRecibida> VisadosFactRecibidas { get; set; }

    public virtual DbSet<VisadosImporte> VisadosImportes { get; set; }

    public virtual DbSet<VisadosImportes2> VisadosImportes2s { get; set; }

    public virtual DbSet<VisadosJustificante> VisadosJustificantes { get; set; }

    public virtual DbSet<VisadosJustificantes2> VisadosJustificantes2s { get; set; }

    public virtual DbSet<VisadosMargeFacem> VisadosMargeFacems { get; set; }

    public virtual DbSet<VisadosMargeFacem2> VisadosMargeFacem2s { get; set; }

    public virtual DbSet<VisadosMargenFacrec> VisadosMargenFacrecs { get; set; }

    public virtual DbSet<VisadosMargenFacrec2> VisadosMargenFacrec2s { get; set; }

    public virtual DbSet<VisadosSoloJust> VisadosSoloJusts { get; set; }

    public virtual DbSet<VisadosTotalRecSm> VisadosTotalRecSms { get; set; }

    public virtual DbSet<VisadosTotalRecSmBk> VisadosTotalRecSmBks { get; set; }

    public virtual DbSet<VistaUnionServMan> VistaUnionServMen { get; set; }

    public virtual DbSet<VstOpcionesAvisoPresupuesto> VstOpcionesAvisoPresupuestos { get; set; }

    public virtual DbSet<VwEmpleadosDptoTotalesHora> VwEmpleadosDptoTotalesHoras { get; set; }

    public virtual DbSet<VwEmpleadosDptoTotalesHora1> VwEmpleadosDptoTotalesHoras1 { get; set; }

    public virtual DbSet<VwFacturasNoContabilizada> VwFacturasNoContabilizadas { get; set; }

    public virtual DbSet<VwPresupuestoClienteReal> VwPresupuestoClienteReals { get; set; }

    public virtual DbSet<VwPresupuestoPartidasSoloUnDpto> VwPresupuestoPartidasSoloUnDptos { get; set; }

    public virtual DbSet<VwSeguimientoFactura> VwSeguimientoFacturas { get; set; }

    public virtual DbSet<VwSeguimientoFacturaOld> VwSeguimientoFacturaOlds { get; set; }

    public virtual DbSet<VwVistaPptoXpartidasDpto> VwVistaPptoXpartidasDptos { get; set; }

    public virtual DbSet<VwtmpCostesPercentCostesDpto> VwtmpCostesPercentCostesDptos { get; set; }

    public virtual DbSet<VwtmpCostesPercentFactDpto> VwtmpCostesPercentFactDptos { get; set; }

    public virtual DbSet<ZTAbono> ZTAbonos { get; set; }

    public virtual DbSet<ZTBanco> ZTBancos { get; set; }

    public virtual DbSet<ZTFacturasProductosImpuesto> ZTFacturasProductosImpuestos { get; set; }

    public virtual DbSet<ZTFacturasRecibidasLineasCoste> ZTFacturasRecibidasLineasCostes { get; set; }

    public virtual DbSet<ZTFotosAplicacion> ZTFotosAplicacions { get; set; }

    public virtual DbSet<ZTLineasProdAlmacen> ZTLineasProdAlmacens { get; set; }

    public virtual DbSet<ZTMatricula> ZTMatriculas { get; set; }

    public virtual DbSet<ZTProductosUdCompra> ZTProductosUdCompras { get; set; }

    public virtual DbSet<ZTSucursale> ZTSucursales { get; set; }

    public virtual DbSet<ZTcCuentasGastosOld> ZTcCuentasGastosOlds { get; set; }

    public virtual DbSet<ZTcCuentasIngresosOld> ZTcCuentasIngresosOlds { get; set; }

    public virtual DbSet<ZTcTiposDocumentacion> ZTcTiposDocumentacions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Persist Security Info=False;Password=faraon;User ID=proliserBD;Initial Catalog=ProliserDesa;Data Source=192.168.1.1\\SQLEXPRESS;Pooling=true;MultipleActiveResultSets=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccessAlmacene>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Almacenes");

            entity.Property(e => e.CodAlmacen)
                .HasMaxLength(50)
                .HasColumnName("cod_almacen");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<AccessAlmacenesMov>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesMov");

            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .HasColumnName("ad");
            entity.Property(e => e.Ao)
                .HasMaxLength(50)
                .HasColumnName("ao");
            entity.Property(e => e.F)
                .HasColumnType("smalldatetime")
                .HasColumnName("f");
            entity.Property(e => e.L).HasColumnName("l");
            entity.Property(e => e.P)
                .HasMaxLength(50)
                .HasColumnName("p");
        });

        modelBuilder.Entity<AccessAlmacenesStockCentral>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockCENTRAL");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockCo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockCO");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockIf>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockIF");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockMe>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockME");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockMy>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockMY");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockNt>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockNT");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockPp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockPP");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockW>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockW");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockX>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockXS");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockXj>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockXJ");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockYt>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockYT");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessAlmacenesStockYz>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_AlmacenesStockYZ");

            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Litros).HasColumnName("LITROS");
            entity.Property(e => e.NºDeProducto)
                .HasMaxLength(20)
                .HasColumnName("Nº_DE_PRODUCTO");
        });

        modelBuilder.Entity<AccessCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Clientes");

            entity.Property(e => e.Banco)
                .HasMaxLength(4)
                .HasColumnName("BANCO");
            entity.Property(e => e.Cif)
                .HasMaxLength(10)
                .HasColumnName("CIF");
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(5)
                .HasColumnName("CODIGO POSTAL");
            entity.Property(e => e.Comercial)
                .HasMaxLength(50)
                .HasColumnName("COMERCIAL");
            entity.Property(e => e.CpCorreo)
                .HasMaxLength(50)
                .HasColumnName("CP CORREO");
            entity.Property(e => e.Cuenta)
                .HasMaxLength(10)
                .HasColumnName("CUENTA");
            entity.Property(e => e.Dc)
                .HasMaxLength(2)
                .HasColumnName("DC");
            entity.Property(e => e.Descuento).HasColumnName("DESCUENTO");
            entity.Property(e => e.DireccionCorreo)
                .HasMaxLength(40)
                .HasColumnName("DIRECCION CORREO");
            entity.Property(e => e.DomicilioSocial)
                .HasMaxLength(40)
                .HasColumnName("DOMICILIO SOCIAL");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .HasColumnName("FAX");
            entity.Property(e => e.FormaDePago)
                .HasMaxLength(50)
                .HasColumnName("FORMA DE PAGO");
            entity.Property(e => e.Localidad)
                .HasMaxLength(40)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.LocalidadCorreo)
                .HasMaxLength(40)
                .HasColumnName("LOCALIDAD CORREO");
            entity.Property(e => e.NºDeCliente)
                .HasMaxLength(4)
                .HasColumnName("Nº DE CLIENTE");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Persona2)
                .HasMaxLength(50)
                .HasColumnName("PERSONA 2");
            entity.Property(e => e.Persona3)
                .HasMaxLength(50)
                .HasColumnName("PERSONA 3");
            entity.Property(e => e.PersonaDeContacto)
                .HasMaxLength(50)
                .HasColumnName("PERSONA DE CONTACTO");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(50)
                .HasColumnName("RAZON SOCIAL");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(4)
                .HasColumnName("SUCURSAL");
            entity.Property(e => e.Telefono1)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 1");
            entity.Property(e => e.Telefono2)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 2");
            entity.Property(e => e.Telefono3)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 3");
            entity.Property(e => e.TipoClienteMailing)
                .HasMaxLength(50)
                .HasColumnName("TIPO CLIENTE MAILING");
            entity.Property(e => e.VencimientoFactura)
                .HasMaxLength(50)
                .HasColumnName("VENCIMIENTO FACTURA");
            entity.Property(e => e.VtoEntrega).HasColumnName("VTO_ENTREGA");
            entity.Property(e => e.Web)
                .HasMaxLength(50)
                .HasColumnName("WEB");
        });

        modelBuilder.Entity<AccessClientesContacto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_ClientesContactos");

            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(5)
                .HasColumnName("CODIGO POSTAL");
            entity.Property(e => e.Domicilio)
                .HasMaxLength(40)
                .HasColumnName("DOMICILIO");
            entity.Property(e => e.Dpto)
                .HasMaxLength(50)
                .HasColumnName("DPTO");
            entity.Property(e => e.EEmail)
                .HasMaxLength(50)
                .HasColumnName("E-EMAIL");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .HasColumnName("FAX");
            entity.Property(e => e.Fijo1)
                .HasMaxLength(50)
                .HasColumnName("FIJO1");
            entity.Property(e => e.Fijo2)
                .HasMaxLength(50)
                .HasColumnName("FIJO2");
            entity.Property(e => e.IComercial).HasColumnName("iComercial");
            entity.Property(e => e.IFacturas).HasColumnName("iFacturas");
            entity.Property(e => e.IFacturasPpal).HasColumnName("iFacturasPpal");
            entity.Property(e => e.IFiscal).HasColumnName("iFiscal");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Localidad)
                .HasMaxLength(40)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.NºDeCliente)
                .HasMaxLength(4)
                .HasColumnName("Nº DE CLIENTE");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Provincia)
                .HasMaxLength(50)
                .HasColumnName("PROVINCIA");
            entity.Property(e => e.TlfMovil)
                .HasMaxLength(50)
                .HasColumnName("TLF_MOVIL");
        });

        modelBuilder.Entity<AccessEmpleado>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Empleados");

            entity.Property(e => e.Apellidos)
                .HasMaxLength(50)
                .HasColumnName("APELLIDOS");
            entity.Property(e => e.Banco)
                .HasMaxLength(50)
                .HasColumnName("BANCO");
            entity.Property(e => e.Botas)
                .HasMaxLength(50)
                .HasColumnName("BOTAS");
            entity.Property(e => e.CC)
                .HasMaxLength(50)
                .HasColumnName("C/C");
            entity.Property(e => e.Camiseta)
                .HasMaxLength(50)
                .HasColumnName("CAMISETA");
            entity.Property(e => e.CarnetDeConducir)
                .HasMaxLength(50)
                .HasColumnName("CARNET DE CONDUCIR");
            entity.Property(e => e.Chaqueta)
                .HasMaxLength(50)
                .HasColumnName("CHAQUETA");
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(50)
                .HasColumnName("CODIGO POSTAL");
            entity.Property(e => e.Departamento)
                .HasMaxLength(50)
                .HasColumnName("DEPARTAMENTO");
            entity.Property(e => e.Depto).HasColumnName("DEPTO");
            entity.Property(e => e.Deptosub).HasColumnName("DEPTOSUB");
            entity.Property(e => e.Direccion)
                .HasMaxLength(50)
                .HasColumnName("DIRECCION");
            entity.Property(e => e.DireccionBanco)
                .HasMaxLength(50)
                .HasColumnName("DIRECCION BANCO");
            entity.Property(e => e.Dni)
                .HasMaxLength(50)
                .HasColumnName("DNI");
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(50)
                .HasColumnName("ESTADO CIVIL");
            entity.Property(e => e.FechaCarnet)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA CARNET");
            entity.Property(e => e.FechaDeAlta)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA DE ALTA");
            entity.Property(e => e.FechaDeBaja)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA DE BAJA");
            entity.Property(e => e.FechaNacimiento)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA NACIMIENTO");
            entity.Property(e => e.FechaRenovacion)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA RENOVACION");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.Mono)
                .HasMaxLength(50)
                .HasColumnName("MONO");
            entity.Property(e => e.Movil)
                .HasMaxLength(50)
                .HasColumnName("MOVIL");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.NºDeMatricula)
                .HasMaxLength(50)
                .HasColumnName("Nº DE MATRICULA");
            entity.Property(e => e.NºHijos).HasColumnName("Nº HIJOS");
            entity.Property(e => e.NºSS)
                .HasMaxLength(50)
                .HasColumnName("Nº S/S");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Pantalon)
                .HasMaxLength(50)
                .HasColumnName("PANTALON");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO");
            entity.Property(e => e.Telefono1)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO1");
            entity.Property(e => e.Telefono2)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO2");
        });

        modelBuilder.Entity<AccessFactura>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Facturas");

            entity.Property(e => e.A)
                .HasMaxLength(50)
                .HasColumnName("a");
            entity.Property(e => e.B)
                .HasMaxLength(250)
                .HasColumnName("b");
            entity.Property(e => e.BaseImponible)
                .HasColumnType("money")
                .HasColumnName("BASE IMPONIBLE");
            entity.Property(e => e.C)
                .HasMaxLength(100)
                .HasColumnName("c");
            entity.Property(e => e.CPostal)
                .HasMaxLength(50)
                .HasColumnName("C_POSTAL");
            entity.Property(e => e.Cif1)
                .HasMaxLength(50)
                .HasColumnName("CIF1");
            entity.Property(e => e.CodigoPostal1)
                .HasMaxLength(50)
                .HasColumnName("CODIGO POSTAL1");
            entity.Property(e => e.D)
                .HasMaxLength(50)
                .HasColumnName("d");
            entity.Property(e => e.DireccionDeServicio)
                .HasMaxLength(250)
                .HasColumnName("DIRECCION DE SERVICIO");
            entity.Property(e => e.DomicilioSocial)
                .HasMaxLength(50)
                .HasColumnName("DOMICILIO SOCIAL");
            entity.Property(e => e.DomicilioSocial1)
                .HasMaxLength(50)
                .HasColumnName("DOMICILIO SOCIAL1");
            entity.Property(e => e.E)
                .HasMaxLength(50)
                .HasColumnName("e");
            entity.Property(e => e.F)
                .HasMaxLength(50)
                .HasColumnName("f");
            entity.Property(e => e.FechaDeVencimiento)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA DE VENCIMIENTO");
            entity.Property(e => e.FechaFactura)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA FACTURA");
            entity.Property(e => e.FormaDePago)
                .HasMaxLength(50)
                .HasColumnName("FORMA DE PAGO");
            entity.Property(e => e.G)
                .HasMaxLength(50)
                .HasColumnName("g");
            entity.Property(e => e.H)
                .HasMaxLength(250)
                .HasColumnName("h");
            entity.Property(e => e.IContacto).HasColumnName("iContacto");
            entity.Property(e => e.IDireccion).HasColumnName("iDireccion");
            entity.Property(e => e.Iva).HasColumnName("iva");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.Localidad1)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD1");
            entity.Property(e => e.NMante).HasColumnName("N_MANTE");
            entity.Property(e => e.NºDeCliente)
                .HasMaxLength(50)
                .HasColumnName("Nº DE CLIENTE");
            entity.Property(e => e.NºDeFactura)
                .HasMaxLength(50)
                .HasColumnName("Nº DE FACTURA");
            entity.Property(e => e.NºDeServicio).HasColumnName("Nº DE SERVICIO");
            entity.Property(e => e.PorcentajeRetencion).HasColumnName("PORCENTAJE_RETENCION");
            entity.Property(e => e.PrContacto)
                .HasMaxLength(50)
                .HasColumnName("PR_CONTACTO");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(50)
                .HasColumnName("RAZON SOCIAL");
            entity.Property(e => e.RazonSocial1)
                .HasMaxLength(50)
                .HasColumnName("RAZON SOCIAL1");
            entity.Property(e => e.Ref)
                .HasMaxLength(10)
                .HasColumnName("REF");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO");
            entity.Property(e => e.Texto)
                .HasColumnType("ntext")
                .HasColumnName("texto");
            entity.Property(e => e.TotalLimpieza).HasColumnName("TOTAL_LIMPIEZA");
            entity.Property(e => e.TotalRestauracion).HasColumnName("TOTAL_RESTAURACION");
        });

        modelBuilder.Entity<AccessFacturaProducto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_FacturaProductos");

            entity.Property(e => e.A)
                .HasMaxLength(50)
                .HasColumnName("a");
            entity.Property(e => e.B)
                .HasMaxLength(250)
                .HasColumnName("b");
            entity.Property(e => e.BaseImponible)
                .HasColumnType("money")
                .HasColumnName("BASE IMPONIBLE");
            entity.Property(e => e.C)
                .HasMaxLength(100)
                .HasColumnName("c");
            entity.Property(e => e.CPostal)
                .HasMaxLength(50)
                .HasColumnName("C_POSTAL");
            entity.Property(e => e.Cif1)
                .HasMaxLength(50)
                .HasColumnName("CIF1");
            entity.Property(e => e.CodigoPostal1)
                .HasMaxLength(50)
                .HasColumnName("CODIGO POSTAL1");
            entity.Property(e => e.D)
                .HasMaxLength(50)
                .HasColumnName("d");
            entity.Property(e => e.DireccionDeServicio)
                .HasMaxLength(100)
                .HasColumnName("DIRECCION DE SERVICIO");
            entity.Property(e => e.DomicilioSocial)
                .HasMaxLength(50)
                .HasColumnName("DOMICILIO SOCIAL");
            entity.Property(e => e.DomicilioSocial1)
                .HasMaxLength(50)
                .HasColumnName("DOMICILIO SOCIAL1");
            entity.Property(e => e.E)
                .HasMaxLength(50)
                .HasColumnName("e");
            entity.Property(e => e.F)
                .HasMaxLength(50)
                .HasColumnName("f");
            entity.Property(e => e.FechaDeVencimiento)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA DE VENCIMIENTO");
            entity.Property(e => e.FechaFactura)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA FACTURA");
            entity.Property(e => e.FormaDePago)
                .HasMaxLength(50)
                .HasColumnName("FORMA DE PAGO");
            entity.Property(e => e.G)
                .HasMaxLength(50)
                .HasColumnName("g");
            entity.Property(e => e.H)
                .HasMaxLength(250)
                .HasColumnName("h");
            entity.Property(e => e.Iva).HasColumnName("iva");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.Localidad1)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD1");
            entity.Property(e => e.NºDeCliente)
                .HasMaxLength(50)
                .HasColumnName("Nº DE CLIENTE");
            entity.Property(e => e.NºDeFactura)
                .HasMaxLength(50)
                .HasColumnName("Nº DE FACTURA");
            entity.Property(e => e.NºDeServicio).HasColumnName("Nº DE SERVICIO");
            entity.Property(e => e.NºPedido).HasColumnName("Nº_Pedido");
            entity.Property(e => e.PorcentajeRetencion).HasColumnName("PORCENTAJE_RETENCION");
            entity.Property(e => e.PrContacto)
                .HasMaxLength(50)
                .HasColumnName("PR_CONTACTO");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(50)
                .HasColumnName("RAZON SOCIAL");
            entity.Property(e => e.RazonSocial1)
                .HasMaxLength(50)
                .HasColumnName("RAZON SOCIAL1");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO");
            entity.Property(e => e.Texto)
                .HasColumnType("ntext")
                .HasColumnName("texto");
        });

        modelBuilder.Entity<AccessFacturaProductosDetalle>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_FacturaProductosDetalles");

            entity.Property(e => e.Actualizado)
                .HasMaxLength(50)
                .HasColumnName("actualizado");
            entity.Property(e => e.Almacen).HasMaxLength(50);
            entity.Property(e => e.Cliente).HasMaxLength(50);
            entity.Property(e => e.DtoProntoPago).HasColumnName("%DTO Pronto Pago");
            entity.Property(e => e.Fecha).HasColumnType("smalldatetime");
            entity.Property(e => e.NFactura)
                .HasMaxLength(50)
                .HasColumnName("N_Factura");
            entity.Property(e => e.NºPedido).HasColumnName("Nº_Pedido");
            entity.Property(e => e.Peso).HasColumnName("peso");
            entity.Property(e => e.Total).HasColumnType("money");
        });

        modelBuilder.Entity<AccessFacturasRecibida>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_FacturasRecibidas");

            entity.Property(e => e.Actualizado)
                .HasMaxLength(2)
                .HasColumnName("ACTUALIZADO");
            entity.Property(e => e.CuentaContable)
                .HasMaxLength(50)
                .HasColumnName("CUENTA_CONTABLE");
            entity.Property(e => e.Descripcion)
                .HasColumnType("ntext")
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.ICodigoProv).HasColumnName("iCodigoProv");
            entity.Property(e => e.ICuentaGasto).HasColumnName("iCuentaGasto");
            entity.Property(e => e.IProveedor).HasColumnName("iProveedor");
            entity.Property(e => e.Importe)
                .HasColumnType("money")
                .HasColumnName("IMPORTE");
            entity.Property(e => e.NºMantenimiento).HasColumnName("Nº_MANTENIMIENTO");
            entity.Property(e => e.NºServicio).HasColumnName("Nº_SERVICIO");
            entity.Property(e => e.Proveedor)
                .HasMaxLength(50)
                .HasColumnName("PROVEEDOR");
            entity.Property(e => e.StrNombreProv)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("strNombreProv");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<AccessFechaFactura>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_FechaFactura");

            entity.Property(e => e.Cliente)
                .HasMaxLength(50)
                .HasColumnName("cliente");
            entity.Property(e => e.FechaDePagoReal)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA DE PAGO REAL");
            entity.Property(e => e.IFormaPago).HasColumnName("iFormaPago");
            entity.Property(e => e.IIva).HasColumnName("iIVA");
            entity.Property(e => e.ITipoFactura).HasColumnName("iTipoFactura");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Importe)
                .HasColumnType("money")
                .HasColumnName("IMPORTE");
            entity.Property(e => e.Note).HasColumnType("ntext");
            entity.Property(e => e.Numero).HasColumnName("numero");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Realizado)
                .HasColumnType("smalldatetime")
                .HasColumnName("realizado");
            entity.Property(e => e.Telf2)
                .HasMaxLength(50)
                .HasColumnName("telf2");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .HasColumnName("tipo");
            entity.Property(e => e.Tlef3)
                .HasMaxLength(50)
                .HasColumnName("tlef3");
            entity.Property(e => e.Tlf1)
                .HasMaxLength(50)
                .HasColumnName("tlf1");
            entity.Property(e => e.VtoEntrega)
                .HasColumnType("smalldatetime")
                .HasColumnName("VTO_ENTREGA");
            entity.Property(e => e.VtoPago)
                .HasColumnType("smalldatetime")
                .HasColumnName("VTO_PAGO");
        });

        modelBuilder.Entity<AccessMantenimiento>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Mantenimientos");

            entity.Property(e => e.CogidoPor)
                .HasMaxLength(50)
                .HasColumnName("COGIDO_POR");
            entity.Property(e => e.Comercial)
                .HasMaxLength(50)
                .HasColumnName("COMERCIAL");
            entity.Property(e => e.DireccionDeServicio)
                .HasMaxLength(50)
                .HasColumnName("DIRECCION DE SERVICIO");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.FechaPeticion)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA_PETICION");
            entity.Property(e => e.Importe)
                .HasColumnType("money")
                .HasColumnName("IMPORTE");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.NPropietario)
                .HasMaxLength(50)
                .HasColumnName("N_Propietario");
            entity.Property(e => e.NºCliente)
                .HasMaxLength(10)
                .HasColumnName("Nº CLIENTE");
            entity.Property(e => e.NºDeFactura)
                .HasMaxLength(50)
                .HasColumnName("Nº DE FACTURA");
            entity.Property(e => e.NºMantenimiento).HasColumnName("Nº MANTENIMIENTO");
            entity.Property(e => e.NºServicio).HasColumnName("Nº SERVICIO");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Operarios1)
                .HasMaxLength(50)
                .HasColumnName("OPERARIOS 1");
            entity.Property(e => e.Operarios2)
                .HasMaxLength(50)
                .HasColumnName("OPERARIOS 2");
            entity.Property(e => e.Operarios3)
                .HasMaxLength(50)
                .HasColumnName("OPERARIOS 3");
            entity.Property(e => e.PedidoPor)
                .HasMaxLength(50)
                .HasColumnName("PEDIDO_POR");
            entity.Property(e => e.Propietario)
                .HasMaxLength(50)
                .HasColumnName("PROPIETARIO");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(50)
                .HasColumnName("RAZON SOCIAL");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<AccessPresupuesto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Presupuestos");

            entity.Property(e => e.CdgoPostalCliente)
                .HasMaxLength(50)
                .HasColumnName("CDGO_POSTAL_CLIENTE");
            entity.Property(e => e.Cliente)
                .HasMaxLength(50)
                .HasColumnName("CLIENTE");
            entity.Property(e => e.CogidoPor)
                .HasMaxLength(20)
                .HasColumnName("Cogido_por");
            entity.Property(e => e.ComentarioP1)
                .HasMaxLength(50)
                .HasColumnName("COMENTARIO_P1");
            entity.Property(e => e.ComentarioP2)
                .HasMaxLength(50)
                .HasColumnName("COMENTARIO_P2");
            entity.Property(e => e.ComentarioP3)
                .HasMaxLength(50)
                .HasColumnName("COMENTARIO_P3");
            entity.Property(e => e.Comercial)
                .HasMaxLength(5)
                .HasColumnName("COMERCIAL");
            entity.Property(e => e.ControlDeEnvio).HasColumnName("CONTROL_DE_ENVIO");
            entity.Property(e => e.CuotaMensual)
                .HasColumnType("money")
                .HasColumnName("CUOTA_MENSUAL");
            entity.Property(e => e.Denegado)
                .HasMaxLength(50)
                .HasColumnName("DENEGADO");
            entity.Property(e => e.DirCliente)
                .HasMaxLength(50)
                .HasColumnName("DIR_CLIENTE");
            entity.Property(e => e.DireccionPto)
                .HasMaxLength(40)
                .HasColumnName("DIRECCION PTO");
            entity.Property(e => e.Duracion).HasColumnName("DURACION");
            entity.Property(e => e.EMailP1)
                .HasMaxLength(50)
                .HasColumnName("E_MAIL_P1");
            entity.Property(e => e.EMailP2)
                .HasMaxLength(50)
                .HasColumnName("E_MAIL_P2");
            entity.Property(e => e.EMailP3)
                .HasMaxLength(50)
                .HasColumnName("E_MAIL_P3");
            entity.Property(e => e.EmpresaSub)
                .HasMaxLength(50)
                .HasColumnName("EMPRESA_SUB");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .HasColumnName("FAX");
            entity.Property(e => e.FaxCarta)
                .HasMaxLength(50)
                .HasColumnName("FAX_CARTA");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA APROBACION");
            entity.Property(e => e.FechaDenegacion)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA  DENEGACION");
            entity.Property(e => e.FechaLlamada)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA_LLAMADA");
            entity.Property(e => e.FechaPto)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA PTO");
            entity.Property(e => e.FechaSub)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA_SUB");
            entity.Property(e => e.Fijo11)
                .HasMaxLength(15)
                .HasColumnName("FIJO11");
            entity.Property(e => e.Fijo21)
                .HasMaxLength(15)
                .HasColumnName("FIJO21");
            entity.Property(e => e.Fijo31)
                .HasMaxLength(15)
                .HasColumnName("FIJO31");
            entity.Property(e => e.FormaDePago)
                .HasMaxLength(150)
                .HasColumnName("FORMA DE PAGO");
            entity.Property(e => e.ImporteSub).HasColumnName("IMPORTE_SUB");
            entity.Property(e => e.Limpieza)
                .HasMaxLength(7)
                .HasColumnName("LIMPIEZA");
            entity.Property(e => e.LocalPresupuestado)
                .HasMaxLength(50)
                .HasColumnName("LOCAL PRESUPUESTADO");
            entity.Property(e => e.Localidad)
                .HasMaxLength(42)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.LocalidadCliente)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD_CLIENTE");
            entity.Property(e => e.MantUnitario)
                .HasColumnType("money")
                .HasColumnName("MANT_UNITARIO");
            entity.Property(e => e.MedioSub)
                .HasMaxLength(50)
                .HasColumnName("MEDIO_SUB");
            entity.Property(e => e.MotivoDenegacion)
                .HasMaxLength(50)
                .HasColumnName("MOTIVO DENEGACION");
            entity.Property(e => e.Movil1)
                .HasMaxLength(15)
                .HasColumnName("MOVIL1");
            entity.Property(e => e.Movil2)
                .HasMaxLength(15)
                .HasColumnName("MOVIL2");
            entity.Property(e => e.Movil3)
                .HasMaxLength(15)
                .HasColumnName("MOVIL3");
            entity.Property(e => e.NCliente)
                .HasMaxLength(4)
                .HasColumnName("n_cliente");
            entity.Property(e => e.NComer)
                .HasMaxLength(50)
                .HasColumnName("N_COMER");
            entity.Property(e => e.NºPresupuesto).HasColumnName("Nº PRESUPUESTO");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.OrigenLlamada)
                .HasMaxLength(5)
                .HasColumnName("ORIGEN LLAMADA");
            entity.Property(e => e.Persona2)
                .HasMaxLength(50)
                .HasColumnName("PERSONA 2");
            entity.Property(e => e.Persona3)
                .HasMaxLength(50)
                .HasColumnName("PERSONA 3");
            entity.Property(e => e.PersonaDeContacto)
                .HasMaxLength(50)
                .HasColumnName("PERSONA DE CONTACTO");
            entity.Property(e => e.PersonaSub)
                .HasMaxLength(50)
                .HasColumnName("PERSONA_SUB");
            entity.Property(e => e.Pintura)
                .HasMaxLength(7)
                .HasColumnName("PINTURA");
            entity.Property(e => e.Precio)
                .HasColumnType("money")
                .HasColumnName("PRECIO");
            entity.Property(e => e.Proteccion)
                .HasMaxLength(7)
                .HasColumnName("PROTECCION");
            entity.Property(e => e.Telefono1)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 1");
            entity.Property(e => e.Telefono2)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 2");
            entity.Property(e => e.Telefono3)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 3");
            entity.Property(e => e.Vencimiento).HasColumnName("VENCIMIENTO");
            entity.Property(e => e.Via)
                .HasMaxLength(50)
                .HasColumnName("VIA");
        });

        modelBuilder.Entity<AccessPresupuestosPartida>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_PresupuestosPartidas");

            entity.Property(e => e.Comentario).HasMaxLength(50);
            entity.Property(e => e.Concepto)
                .HasMaxLength(50)
                .HasColumnName("concepto");
            entity.Property(e => e.NPresu).HasColumnName("n_presu");
        });

        modelBuilder.Entity<AccessPropietario>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Propietarios");

            entity.Property(e => e.Codigo)
                .HasMaxLength(4)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<AccessServicio>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_Servicios");

            entity.Property(e => e.BaseComisión)
                .HasColumnType("money")
                .HasColumnName("BASE COMISIÓN");
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(50)
                .HasColumnName("CODIGO POSTAL");
            entity.Property(e => e.Comercial)
                .HasMaxLength(50)
                .HasColumnName("COMERCIAL");
            entity.Property(e => e.Comision).HasColumnName("COMISION");
            entity.Property(e => e.Control)
                .HasMaxLength(1)
                .HasColumnName("control");
            entity.Property(e => e.CuotaMes)
                .HasColumnType("money")
                .HasColumnName("CUOTA MES");
            entity.Property(e => e.DireccionDeServicio)
                .HasMaxLength(50)
                .HasColumnName("DIRECCION DE SERVICIO");
            entity.Property(e => e.Facturacion)
                .HasMaxLength(50)
                .HasColumnName("FACTURACION");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.FechaFinal)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA FINAL");
            entity.Property(e => e.FechaInicial)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA INICIAL");
            entity.Property(e => e.Limpieza).HasColumnName("LIMPIEZA");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.Mant).HasColumnName("mant");
            entity.Property(e => e.NPresupuesto).HasColumnName("N_PRESUPUESTO");
            entity.Property(e => e.NºDeCliente)
                .HasMaxLength(50)
                .HasColumnName("Nº DE CLIENTE");
            entity.Property(e => e.NºDeFactura)
                .HasMaxLength(50)
                .HasColumnName("Nº DE FACTURA");
            entity.Property(e => e.NºServicio).HasColumnName("Nº SERVICIO");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Operarios1)
                .HasMaxLength(50)
                .HasColumnName("OPERARIOS 1");
            entity.Property(e => e.Operarios2)
                .HasMaxLength(50)
                .HasColumnName("OPERARIOS 2");
            entity.Property(e => e.Operarios3)
                .HasMaxLength(50)
                .HasColumnName("OPERARIOS 3");
            entity.Property(e => e.OrigenDeLlamada)
                .HasMaxLength(50)
                .HasColumnName("ORIGEN DE LLAMADA");
            entity.Property(e => e.Pintura).HasColumnName("PINTURA");
            entity.Property(e => e.PrecioSinIva)
                .HasColumnType("money")
                .HasColumnName("PRECIO SIN IVA");
            entity.Property(e => e.Propietario)
                .HasMaxLength(50)
                .HasColumnName("PROPIETARIO");
            entity.Property(e => e.Proteccion)
                .HasMaxLength(50)
                .HasColumnName("PROTECCION");
            entity.Property(e => e.TipoContrato)
                .HasMaxLength(50)
                .HasColumnName("TIPO CONTRATO");
            entity.Property(e => e.TrbSubcon)
                .HasColumnType("money")
                .HasColumnName("TRB_SUBCON");
            entity.Property(e => e.Via)
                .HasMaxLength(50)
                .HasColumnName("VIA");
        });

        modelBuilder.Entity<AccessServiciosDetalle>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Access_ServiciosDetalle");

            entity.Property(e => e.AuxCal).HasColumnName("aux_cal");
            entity.Property(e => e.Descripcion)
                .HasColumnType("ntext")
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.ImpAux).HasColumnName("imp_aux");
            entity.Property(e => e.NMant).HasColumnName("N_MANT");
            entity.Property(e => e.NServico).HasColumnName("N_SERVICO");
            entity.Property(e => e.PrecioUnitario).HasColumnName("PRECIO_UNITARIO");
            entity.Property(e => e.TL).HasColumnName("t_l");
            entity.Property(e => e.TR).HasColumnName("t_r");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .HasColumnName("TIPO");
            entity.Property(e => e.Tipo1)
                .HasMaxLength(50)
                .HasColumnName("tipo1");
            entity.Property(e => e.TipoServicio)
                .HasMaxLength(1)
                .HasColumnName("TIPO_SERVICIO");
            entity.Property(e => e.Total).HasColumnName("TOTAL");
            entity.Property(e => e.Unidades).HasColumnName("UNIDADES");
        });

        modelBuilder.Entity<AjustesFactAnticipadum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES FACT ANTICIPADA");

            entity.Property(e => e.Ags).HasColumnName("AGS");
            entity.Property(e => e.Biags).HasColumnName("BIAGS");
            entity.Property(e => e.Birst).HasColumnName("BIRST");
            entity.Property(e => e.Biver).HasColumnName("BIVER");
            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.UltFra).HasColumnType("datetime");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<AjustesFrec>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES FREC");

            entity.Property(e => e.FarFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAR_Fecha");
            entity.Property(e => e.FrlBaseImponible).HasColumnName("FRL_BaseImponible");
            entity.Property(e => e.FrlCfDep).HasColumnName("FRL_CF_Dep");
            entity.Property(e => e.Num)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.SubAgs).HasColumnName("SubAGS");
            entity.Property(e => e.SubRst).HasColumnName("SubRST");
            entity.Property(e => e.SubVer).HasColumnName("SubVER");
        });

        modelBuilder.Entity<AjustesHorasParte>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES HORAS PARTES");

            entity.Property(e => e.CosteHoras).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.Num)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.PisfFecha)
                .HasColumnType("datetime")
                .HasColumnName("PISF_Fecha");
        });

        modelBuilder.Entity<AjustesMovPp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES MOV PP");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Num)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.ProdAgs).HasColumnName("ProdAGS");
            entity.Property(e => e.ProdRst).HasColumnName("ProdRST");
            entity.Property(e => e.ProdVer).HasColumnName("ProdVER");
        });

        modelBuilder.Entity<AjustesPartesPp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES PARTES PP");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Num)
                .HasMaxLength(31)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AjustesPc>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES PC");

            entity.Property(e => e.Coste).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.HorasAgs)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasAGS");
            entity.Property(e => e.HorasRst)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasRST");
            entity.Property(e => e.HorasVer)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasVER");
            entity.Property(e => e.Num)
                .HasMaxLength(31)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AjustesPi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES PI");

            entity.Property(e => e.Coste)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("COSTE");
            entity.Property(e => e.EmCfDep).HasColumnName("EM_CF_DEP");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.HorasAgs)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasAGS");
            entity.Property(e => e.HorasRst)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasRST");
            entity.Property(e => e.HorasVer)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasVER");
            entity.Property(e => e.Num)
                .HasMaxLength(31)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AjustesSsMm>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AJUSTES_SS_MM");

            entity.Property(e => e.Ags).HasColumnName("AGS");
            entity.Property(e => e.Biags).HasColumnName("BIAGS");
            entity.Property(e => e.Birst).HasColumnName("BIRST");
            entity.Property(e => e.Biver).HasColumnName("BIVER");
            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.UltFra).HasColumnType("datetime");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<AjustesUnionUltFacPc>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Ajustes Union Ult Fac PC");

            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Horas).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.HorasAgs)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasAGS");
            entity.Property(e => e.HorasRst)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasRST");
            entity.Property(e => e.HorasVer)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasVER");
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<AjustesUnionUltFraFrec>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Ajustes union ult fra frec");

            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.UltFra)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AjustesUnionUltFraPi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Ajustes union UltFra PI");

            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Horas).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.HorasAgs)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasAGS");
            entity.Property(e => e.HorasRst)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasRST");
            entity.Property(e => e.HorasVer)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HorasVER");
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<AjustesUnionUltFraProd>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Ajustes Union ult fra prod");

            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.UltFra)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AntiguotFactuasApuntesComentario>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ANTIGUOT_FactuasApuntesComentarios");

            entity.Property(e => e.ApcCfApu).HasColumnName("APC_CF_APU");
            entity.Property(e => e.ApcCfEm).HasColumnName("APC_CF_EM");
            entity.Property(e => e.ApcClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("APC_Clave");
            entity.Property(e => e.ApcComentario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APC_Comentario");
            entity.Property(e => e.ApcFecha)
                .HasColumnType("datetime")
                .HasColumnName("APC_Fecha");
        });

        modelBuilder.Entity<AntiguotFactura>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ANTIGUOT_Facturas");

            entity.Property(e => e.FacBaseImponible)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("FAC_BaseImponible");
            entity.Property(e => e.FacCfCdr).HasColumnName("FAC_CF_CDR");
            entity.Property(e => e.FacCfCfp).HasColumnName("FAC_CF_CFP");
            entity.Property(e => e.FacCfClc).HasColumnName("FAC_CF_CLC");
            entity.Property(e => e.FacCfCli).HasColumnName("FAC_CF_CLI");
            entity.Property(e => e.FacCfIva).HasColumnName("FAC_CF_IVA");
            entity.Property(e => e.FacCfMan).HasColumnName("FAC_CF_MAN");
            entity.Property(e => e.FacCfSer).HasColumnName("FAC_CF_SER");
            entity.Property(e => e.FacClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("FAC_Clave");
            entity.Property(e => e.FacEnContabilidad).HasColumnName("FAC_EnContabilidad");
            entity.Property(e => e.FacEsAorigen).HasColumnName("FAC_EsAOrigen");
            entity.Property(e => e.FacFecEntregaReal)
                .HasColumnType("datetime")
                .HasColumnName("FAC_FecEntregaReal");
            entity.Property(e => e.FacFecRetencion)
                .HasColumnType("datetime")
                .HasColumnName("FAC_FecRetencion");
            entity.Property(e => e.FacFecVtoReal)
                .HasColumnType("datetime")
                .HasColumnName("FAC_FecVtoReal");
            entity.Property(e => e.FacFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAC_Fecha");
            entity.Property(e => e.FacMiReferencia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAC_MiReferencia");
            entity.Property(e => e.FacNumCompleto)
                .HasMaxLength(7)
                .HasColumnName("FAC_NumCompleto");
            entity.Property(e => e.FacNumero).HasColumnName("FAC_Numero");
            entity.Property(e => e.FacPagada).HasColumnName("FAC_Pagada");
            entity.Property(e => e.FacReferencia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FAC_Referencia");
            entity.Property(e => e.FacRetencion).HasColumnName("FAC_Retencion");
            entity.Property(e => e.FacSerie)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAC_Serie");
        });

        modelBuilder.Entity<AntiguotFacturasLinea>(entity =>
        {
            entity.HasKey(e => e.FalClave)
                .HasName("PK_T_FacturasLineas")
                .HasFillFactor(80);

            entity.ToTable("ANTIGUOT_FacturasLineas");

            entity.Property(e => e.FalClave).HasColumnName("FAL_Clave");
            entity.Property(e => e.FalCfFac).HasColumnName("FAL_CF_FAC");
            entity.Property(e => e.FalCfPar).HasColumnName("FAL_CF_PAR");
            entity.Property(e => e.FalPrecioUd)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("FAL_PrecioUd");
            entity.Property(e => e.FalSigno).HasColumnName("FAL_Signo");
            entity.Property(e => e.FalTitulo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FAL_Titulo");
            entity.Property(e => e.FalUnidades).HasColumnName("FAL_Unidades");
        });

        modelBuilder.Entity<AntiguotFacturasNumero>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ANTIGUOT_FacturasNumeros");

            entity.HasIndex(e => new { e.FanTipoA, e.FanTipoP, e.FanFecha }, "IX_T_FacturasNumeros")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FanClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("FAN_Clave");
            entity.Property(e => e.FanFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAN_Fecha");
            entity.Property(e => e.FanTipoA).HasColumnName("FAN_TipoA");
            entity.Property(e => e.FanTipoN).HasColumnName("FAN_TipoN");
            entity.Property(e => e.FanTipoP).HasColumnName("FAN_TipoP");
        });

        modelBuilder.Entity<AntiguotFacturasPartida>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ANTIGUOT_FacturasPartidas");

            entity.HasIndex(e => e.FpaCfFac, "IX_T_FacturasPartidas").HasFillFactor(80);

            entity.Property(e => e.FpaCfFac).HasColumnName("FPA_CF_FAC");
            entity.Property(e => e.FpaCfPar).HasColumnName("FPA_CF_PAR");
        });

        modelBuilder.Entity<CalendarioCobro>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Calendario_cobros");

            entity.Property(e => e.Cliente).HasMaxLength(150);
            entity.Property(e => e.CodFormaPago)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CodigoCliente)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Comercial).HasMaxLength(200);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.FasClave).HasColumnName("FAS_Clave");
            entity.Property(e => e.FechaApunte).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaFactura).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaProximaLlamada).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaUltimaLlamada).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaVtoTeorica).HasColumnType("smalldatetime");
            entity.Property(e => e.InfcalendarioId)
                .ValueGeneratedOnAdd()
                .HasColumnName("INFCalendario_Id");
            entity.Property(e => e.Localidad).HasMaxLength(100);
            entity.Property(e => e.NombreContacto).HasMaxLength(100);
            entity.Property(e => e.NumFactura)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NumeroDir).HasMaxLength(15);
            entity.Property(e => e.TfnoContacto).HasMaxLength(50);
            entity.Property(e => e.Tipo).HasMaxLength(50);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<CmsAliases4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CMS_Aliases4");

            entity.HasIndex(e => e.ObjectId, "CMS_Aliases4_0").HasFillFactor(80);

            entity.HasIndex(e => e.AliasIsTruncated, "CMS_Aliases4_1").HasFillFactor(80);

            entity.HasIndex(e => e.Alias, "CMS_Aliases4_2").HasFillFactor(80);

            entity.Property(e => e.Alias).HasMaxLength(255);
            entity.Property(e => e.ObjectId).HasColumnName("ObjectID");
        });

        modelBuilder.Entity<CmsIdNumbers4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CMS_IdNumbers4");

            entity.Property(e => e.IdName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NextId).HasColumnType("numeric(12, 0)");
            entity.Property(e => e.Odm000d612ac7d7OdmcomputersLocal)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("ODM000D612AC7D7_ODMCOMPUTERS_LOCAL");
        });

        modelBuilder.Entity<CmsInfoObjects4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CMS_InfoObjects4");

            entity.HasIndex(e => e.ObjectId, "CMS_InfoObjects4_0")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.ParentId, "CMS_InfoObjects4_1").HasFillFactor(80);

            entity.HasIndex(e => e.OwnerId, "CMS_InfoObjects4_2").HasFillFactor(80);

            entity.HasIndex(e => e.TypeId, "CMS_InfoObjects4_3").HasFillFactor(80);

            entity.HasIndex(e => e.LastModifyTime, "CMS_InfoObjects4_4").HasFillFactor(80);

            entity.HasIndex(e => e.NextRunTime, "CMS_InfoObjects4_5").HasFillFactor(80);

            entity.HasIndex(e => e.ScheduleStatus, "CMS_InfoObjects4_7").HasFillFactor(80);

            entity.HasIndex(e => e.LovKey, "LOV_KEY_index").HasFillFactor(80);

            entity.HasIndex(e => e.ObjNameIsTruncated, "ObjNameIsTruncated_index").HasFillFactor(80);

            entity.HasIndex(e => e.ObjName, "ObjName_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiCuid, "SI_CUID_index")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.SiGuid, "SI_GUID_index")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.SiHiddenObject, "SI_HIDDEN_OBJECT_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiInstanceObject, "SI_INSTANCE_OBJECT_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiKeywordisTruncated, "SI_KEYWORDIsTruncated_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiKeyword, "SI_KEYWORD_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiNameduser, "SI_NAMEDUSER_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiPluginObject, "SI_PLUGIN_OBJECT_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiRecurring, "SI_RECURRING_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiRuid, "SI_RUID_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiRunnableObject, "SI_RUNNABLE_OBJECT_index").HasFillFactor(80);

            entity.HasIndex(e => e.SiTable, "SI_TABLE_index").HasFillFactor(80);

            entity.Property(e => e.Aliases).HasMaxLength(255);
            entity.Property(e => e.Crc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CRC");
            entity.Property(e => e.LastModifyTime)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LovKey)
                .HasMaxLength(18)
                .HasColumnName("LOV_KEY");
            entity.Property(e => e.NextRunTime)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ObjFlags).HasColumnType("numeric(12, 0)");
            entity.Property(e => e.ObjName).HasMaxLength(255);
            entity.Property(e => e.ObjNameIsTruncated).HasColumnType("numeric(12, 0)");
            entity.Property(e => e.ObjectId)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("ObjectID");
            entity.Property(e => e.OwnerId)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("OwnerID");
            entity.Property(e => e.ParentId)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("ParentID");
            entity.Property(e => e.Properties).HasColumnType("image");
            entity.Property(e => e.ScheduleStatus).HasColumnType("numeric(12, 0)");
            entity.Property(e => e.SiCuid)
                .HasMaxLength(56)
                .HasColumnName("SI_CUID");
            entity.Property(e => e.SiGuid)
                .HasMaxLength(56)
                .HasColumnName("SI_GUID");
            entity.Property(e => e.SiHiddenObject)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_HIDDEN_OBJECT");
            entity.Property(e => e.SiInstanceObject)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_INSTANCE_OBJECT");
            entity.Property(e => e.SiKeyword)
                .HasMaxLength(255)
                .HasColumnName("SI_KEYWORD");
            entity.Property(e => e.SiKeywordisTruncated)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_KEYWORDIsTruncated");
            entity.Property(e => e.SiNameduser)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_NAMEDUSER");
            entity.Property(e => e.SiPluginObject)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_PLUGIN_OBJECT");
            entity.Property(e => e.SiRecurring)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_RECURRING");
            entity.Property(e => e.SiRuid)
                .HasMaxLength(56)
                .HasColumnName("SI_RUID");
            entity.Property(e => e.SiRunnableObject)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_RUNNABLE_OBJECT");
            entity.Property(e => e.SiTable)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("SI_TABLE");
            entity.Property(e => e.TypeId)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("TypeID");
            entity.Property(e => e.UserFlags).HasColumnType("numeric(12, 0)");
        });

        modelBuilder.Entity<CmsRelations4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CMS_RELATIONS4");

            entity.HasIndex(e => e.Childid, "CMS_RELATIONS4_1").HasFillFactor(80);

            entity.HasIndex(e => e.Ordinal, "CMS_RELATIONS4_2").HasFillFactor(80);

            entity.HasIndex(e => e.Parentid, "CMS_RELATIONS4_3").HasFillFactor(80);

            entity.HasIndex(e => e.Relationshipid, "CMS_RELATIONS4_4").HasFillFactor(80);

            entity.Property(e => e.Childid)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("CHILDID");
            entity.Property(e => e.Ismember)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("ISMEMBER");
            entity.Property(e => e.Ordinal)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("ORDINAL");
            entity.Property(e => e.Parentid)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("PARENTID");
            entity.Property(e => e.Relationshipid)
                .HasColumnType("numeric(12, 0)")
                .HasColumnName("RELATIONSHIPID");
        });

        modelBuilder.Entity<CmsVersionInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CMS_VersionInfo");

            entity.Property(e => e.BuildVersion)
                .HasMaxLength(64)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ControlAlmacenAgru>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("controlAlmacenAgru");

            entity.Property(e => e.CalCfAl).HasColumnName("CAL_CF_AL");
            entity.Property(e => e.CalCfPrd).HasColumnName("CAL_CF_PRD");
        });

        modelBuilder.Entity<DireccionesGeo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DireccionesGEO");

            entity.Property(e => e.Direccion).HasMaxLength(226);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DireccionesGeopresup>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DireccionesGEOPresup");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion).HasMaxLength(226);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("EMPLEADOS");

            entity.Property(e => e.Codigo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CODIGO");
            entity.Property(e => e.DepCodigo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEP_Codigo");
            entity.Property(e => e.EmClave).HasColumnName("EM_Clave");
            entity.Property(e => e.EmFecBaja)
                .HasColumnType("datetime")
                .HasColumnName("EM_FecBaja");
            entity.Property(e => e.EmRellenaParte).HasColumnName("EM_Rellena_Parte");
            entity.Property(e => e.Empleado1)
                .HasMaxLength(701)
                .IsUnicode(false)
                .HasColumnName("EMPLEADO");
        });

        modelBuilder.Entity<FactPendientesSoloRetencion>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Fact_Pendientes_solo_retencion");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Factura)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.FechaApunte).HasColumnType("datetime");
            entity.Property(e => e.FechaFra).HasColumnType("datetime");
            entity.Property(e => e.RetencionPagada).HasColumnType("datetime");
            entity.Property(e => e.Serie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FacturacionDePintada>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Facturacion de pintadas");

            entity.Property(e => e.CliCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CLI_Codigo");
            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.FasBitotallImpresion).HasColumnName("FAS_BITotallImpresion");
            entity.Property(e => e.FasCfMan).HasColumnName("FAS_CF_MAN");
            entity.Property(e => e.FasCfSer).HasColumnName("FAS_CF_SER");
            entity.Property(e => e.FasFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAS_Fecha");
            entity.Property(e => e.FasNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAS_Numero");
            entity.Property(e => e.FasSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAS_Serie");
        });

        modelBuilder.Entity<FormasPago>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FormasPago");

            entity.Property(e => e.Banco)
                .HasMaxLength(50)
                .HasColumnName("BANCO");
            entity.Property(e => e.CC)
                .HasMaxLength(50)
                .HasColumnName("C/C");
            entity.Property(e => e.CodigoPago)
                .HasMaxLength(50)
                .HasColumnName("CODIGO PAGO");
            entity.Property(e => e.CodigoPostalBanco)
                .HasMaxLength(50)
                .HasColumnName("CODIGO POSTAL BANCO");
            entity.Property(e => e.DigitosControlBanco)
                .HasMaxLength(50)
                .HasColumnName("DIGITOS CONTROL BANCO");
            entity.Property(e => e.DireccionBanco)
                .HasMaxLength(50)
                .HasColumnName("DIRECCION BANCO");
            entity.Property(e => e.LocalidadBanco)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD BANCO");
            entity.Property(e => e.Proliser)
                .HasMaxLength(50)
                .HasColumnName("PROLISER");
            entity.Property(e => e.TipoDePago)
                .HasMaxLength(110)
                .HasColumnName("TIPO DE PAGO");
        });

        modelBuilder.Entity<FraRecMargenBruto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FraRecMargenBruto");

            entity.Property(e => e.Codapp)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FarFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAR_Fecha");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Sm).HasColumnName("SM");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HorasDeUnServicio>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Horas de un servicio");

            entity.Property(e => e.Apellidos)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Codigo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.HoraExtra)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("Hora_Extra");
            entity.Property(e => e.HoraNormal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("Hora_Normal");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HorasExtra>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Horas_extras");

            entity.Property(e => e.Baja)
                .HasColumnType("datetime")
                .HasColumnName("BAJA");
            entity.Property(e => e.Codigo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Dep)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.EmClave).HasColumnName("EM_Clave");
            entity.Property(e => e.Empleado)
                .HasMaxLength(701)
                .IsUnicode(false)
                .HasColumnName("EMPLEADO");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Horas).HasColumnType("decimal(15, 4)");
            entity.Property(e => e.Parte).HasColumnName("PARTE");
            entity.Property(e => e.Sm)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("SM");
        });

        modelBuilder.Entity<HorasExtrasFinal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HORAS_EXTRAS_FINAL");

            entity.Property(e => e.Codigo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CODIGO");
            entity.Property(e => e.DepCodigo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEP_Codigo");
            entity.Property(e => e.EmFecBaja)
                .HasColumnType("datetime")
                .HasColumnName("EM_FecBaja");
            entity.Property(e => e.EmRellenaParte).HasColumnName("EM_Rellena_Parte");
            entity.Property(e => e.Empleado)
                .HasMaxLength(701)
                .IsUnicode(false)
                .HasColumnName("EMPLEADO");
            entity.Property(e => e.Expr1)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Horas).HasColumnType("decimal(13, 2)");
        });

        modelBuilder.Entity<ImpServiciosproteccion>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasFillFactor(80);

            entity.ToTable("imp_serviciosproteccion");

            entity.Property(e => e.Codigo)
                .ValueGeneratedNever()
                .HasColumnName("codigo");
            entity.Property(e => e.Des)
                .HasMaxLength(50)
                .HasColumnName("des");
        });

        modelBuilder.Entity<ImpTiposmantenimiento>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasFillFactor(80);

            entity.ToTable("imp_tiposmantenimiento");

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Des1)
                .HasMaxLength(50)
                .HasColumnName("des1");
            entity.Property(e => e.Des2)
                .HasMaxLength(100)
                .HasColumnName("des2");
        });

        modelBuilder.Entity<ImportePartidasSer>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Importe_Partidas_Ser");

            entity.Property(e => e.Importe).HasColumnName("IMPORTE");
            entity.Property(e => e.ParCfDep).HasColumnName("PAR_CF_DEP");
            entity.Property(e => e.ParCfSer).HasColumnName("PAR_CF_SER");
        });

        modelBuilder.Entity<InformeAjustesDepartamento>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("InformeAjustesDepartamentos");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.Limp).HasColumnName("limp");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Rst).HasColumnName("rst");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Ver).HasColumnName("ver");
        });

        modelBuilder.Entity<InformespublicidadRatio>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.OrigenllamadaId }).HasFillFactor(80);

            entity.ToTable("informespublicidad_ratio");

            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.OrigenllamadaId).HasColumnName("origenllamada_id");
            entity.Property(e => e.CosteAa)
                .HasDefaultValue(0.0)
                .HasColumnName("costeAA");
            entity.Property(e => e.Costeu)
                .HasDefaultValue(0.0)
                .HasColumnName("costeu");
            entity.Property(e => e.FacturacionMedia)
                .HasDefaultValue(0.0)
                .HasColumnName("facturacionMedia");
            entity.Property(e => e.Numero)
                .HasDefaultValue(0)
                .HasColumnName("numero");
            entity.Property(e => e.Porcena)
                .HasDefaultValue(0.0)
                .HasColumnName("porcena");
            entity.Property(e => e.PublicidadP)
                .HasDefaultValue(0.0)
                .HasColumnName("publicidadP");
        });

        modelBuilder.Entity<InventarioA31012023>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Inventario a 31_01_2023");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FechaFinPrecioProducto).HasColumnType("datetime");
            entity.Property(e => e.Producto)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Proveedor)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Riesgo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InventarioMovTotal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Inventario_Mov_total");

            entity.Property(e => e.CalCantidad).HasColumnName("CAL_Cantidad");
            entity.Property(e => e.CalCfAl).HasColumnName("CAL_CF_AL");
            entity.Property(e => e.CalCfPrd).HasColumnName("CAL_CF_PRD");
        });

        modelBuilder.Entity<JorgePrueba>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("jorge prueba");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Tipo)
                .HasMaxLength(13)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Listassmm>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("listassmm");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Limp).HasColumnName("limp");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Rst).HasColumnName("rst");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Ver).HasColumnName("ver");
        });

        modelBuilder.Entity<Listum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("lista");

            entity.Property(e => e.Aplicacion)
                .HasMaxLength(350)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MargenRecibidasPrueba>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("MARGEN RECIBIDAS PRUEBA");

            entity.Property(e => e.FactPto).HasColumnName("Fact_Pto");
            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MmObrasAbierta>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("MM OBRAS ABIERTAS");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo).HasMaxLength(194);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<NuriaSsptesTerminar>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("NuriaSSPtesTerminar");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PreLocal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRE_Local");
            entity.Property(e => e.Provincia).HasMaxLength(30);
        });

        modelBuilder.Entity<ObrasAbiertasCostesFacturado>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Abiertas_Costes_Facturados");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.CfHoras)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("CF_Horas");
            entity.Property(e => e.CfProducto).HasColumnName("CF_Producto");
            entity.Property(e => e.CfSubcontrata).HasColumnName("CF_Subcontrata");
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Facturacion).HasColumnType("decimal(20, 2)");
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo).HasMaxLength(194);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<ObrasAbiertasCostesNoFact>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Abiertas_Costes_No_Fact");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.HorasNoFact)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("Horas_No_Fact");
            entity.Property(e => e.ProductoNoFact).HasColumnName("Producto_No_Fact");
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubNoFact).HasColumnName("Sub_No_Fact");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo).HasMaxLength(194);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<ObrasCosteHora>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Coste_Horas");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.HorasNoFact)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("Horas_No_Fact");
            entity.Property(e => e.Propietario)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UltFra)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObrasCosteProducto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Coste_Producto");

            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObrasCosteSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Coste_Sub");

            entity.Property(e => e.SubNoFact).HasColumnName("Sub_No_Fact");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObrasCostesFactHora>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Costes_Fact_Horas");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.HorasNoFact)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("Horas_No_Fact");
            entity.Property(e => e.Propietario)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UltFra)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObrasCostesFactProducto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Costes_Fact_Producto");

            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObrasCostesFactSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Obras_Costes_Fact_Sub");

            entity.Property(e => e.SubNoFact).HasColumnName("Sub_No_Fact");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PartesC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("partesC");

            entity.Property(e => e.EmCodigo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Codigo");
            entity.Property(e => e.PpmsCfMantenimiento).HasColumnName("PPMS_CF_Mantenimiento");
            entity.Property(e => e.PpmsCfServicio).HasColumnName("PPMS_CF_Servicio");
            entity.Property(e => e.PpmsHextra)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PPMS_HExtra");
            entity.Property(e => e.PpmsHnormal)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PPMS_HNormal");
        });

        modelBuilder.Entity<PartesI>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("partesI");

            entity.Property(e => e.EmCodigo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Codigo");
            entity.Property(e => e.PisfCfMantenimiento).HasColumnName("PISF_CF_Mantenimiento");
            entity.Property(e => e.PisfCfServicio).HasColumnName("PISF_CF_Servicio");
            entity.Property(e => e.PisfHorasExtra)
                .HasMaxLength(7)
                .HasColumnName("PISF_HorasExtra");
            entity.Property(e => e.PisfHorasNormales)
                .HasMaxLength(7)
                .HasColumnName("PISF_HorasNormales");
        });

        modelBuilder.Entity<Presto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PRESTO");

            entity.Property(e => e.CapDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CAP_Descripcion");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.ProCfDep).HasColumnName("PRO_CF_DEP");
            entity.Property(e => e.ProCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRO_Codigo");
            entity.Property(e => e.ProComentarios)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("PRO_Comentarios");
            entity.Property(e => e.ProMetros).HasColumnName("PRO_Metros");
            entity.Property(e => e.ProPrecioUd).HasColumnName("PRO_PrecioUd");
            entity.Property(e => e.ProTipoUnidad).HasColumnName("PRO_TipoUnidad");
            entity.Property(e => e.ProTitulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRO_Titulo");
        });

        modelBuilder.Entity<PrestoC1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Presto_C1");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Comentarios)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Dep)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.PrecioUd)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.TipoUnidad)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PrestoC2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Presto_C2");

            entity.Property(e => e.Codigo)
                .HasMaxLength(21)
                .IsUnicode(false);
            entity.Property(e => e.Comentarios)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Dep)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.PrecioUd).HasMaxLength(30);
            entity.Property(e => e.TipoUnidad)
                .HasMaxLength(50)
                .HasColumnName("tipoUnidad");
            entity.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PrestoC3>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Presto_C3");

            entity.Property(e => e.Codigo)
                .HasMaxLength(21)
                .IsUnicode(false);
            entity.Property(e => e.Comentarios)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.Dep)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.Metros)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.PrecioUd)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.TipoUnidad)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PrestoFinal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("PRESTO_FINAL");

            entity.Property(e => e.Codigo)
                .HasMaxLength(41)
                .IsUnicode(false);
            entity.Property(e => e.Comentarios)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.Dep)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.PrecioUd).HasMaxLength(30);
            entity.Property(e => e.TipoUnidad).HasMaxLength(50);
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PruebaSsCUltFra>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("prueba ss c ult fra");

            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.Est)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("EST");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Result>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CuentaContable)
                .HasMaxLength(7)
                .HasColumnName("CUENTA_CONTABLE");
            entity.Property(e => e.DescripcionCuenta)
                .HasMaxLength(50)
                .HasColumnName("DESCRIPCION_CUENTA");
        });

        modelBuilder.Entity<Resultados3>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Resultados3");

            entity.Property(e => e.CdgoPostalCliente)
                .HasMaxLength(50)
                .HasColumnName("CDGO_POSTAL_CLIENTE");
            entity.Property(e => e.Cliente)
                .HasMaxLength(50)
                .HasColumnName("CLIENTE");
            entity.Property(e => e.CogidoPor)
                .HasMaxLength(20)
                .HasColumnName("Cogido_por");
            entity.Property(e => e.ComentarioP1)
                .HasMaxLength(50)
                .HasColumnName("COMENTARIO_P1");
            entity.Property(e => e.ComentarioP2)
                .HasMaxLength(50)
                .HasColumnName("COMENTARIO_P2");
            entity.Property(e => e.ComentarioP3)
                .HasMaxLength(50)
                .HasColumnName("COMENTARIO_P3");
            entity.Property(e => e.Comercial)
                .HasMaxLength(5)
                .HasColumnName("COMERCIAL");
            entity.Property(e => e.ControlDeEnvio).HasColumnName("CONTROL_DE_ENVIO");
            entity.Property(e => e.CuotaMensual)
                .HasColumnType("money")
                .HasColumnName("CUOTA_MENSUAL");
            entity.Property(e => e.Denegado)
                .HasMaxLength(50)
                .HasColumnName("DENEGADO");
            entity.Property(e => e.DirCliente)
                .HasMaxLength(50)
                .HasColumnName("DIR_CLIENTE");
            entity.Property(e => e.DireccionPto)
                .HasMaxLength(40)
                .HasColumnName("DIRECCION PTO");
            entity.Property(e => e.Duracion).HasColumnName("DURACION");
            entity.Property(e => e.EMailP1)
                .HasMaxLength(50)
                .HasColumnName("E_MAIL_P1");
            entity.Property(e => e.EMailP2)
                .HasMaxLength(50)
                .HasColumnName("E_MAIL_P2");
            entity.Property(e => e.EMailP3)
                .HasMaxLength(50)
                .HasColumnName("E_MAIL_P3");
            entity.Property(e => e.EmpresaSub)
                .HasMaxLength(50)
                .HasColumnName("EMPRESA_SUB");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .HasColumnName("FAX");
            entity.Property(e => e.FaxCarta)
                .HasMaxLength(50)
                .HasColumnName("FAX_CARTA");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA APROBACION");
            entity.Property(e => e.FechaDenegacion)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA  DENEGACION");
            entity.Property(e => e.FechaLlamada)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA_LLAMADA");
            entity.Property(e => e.FechaPto)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA PTO");
            entity.Property(e => e.FechaSub)
                .HasColumnType("smalldatetime")
                .HasColumnName("FECHA_SUB");
            entity.Property(e => e.Fijo11)
                .HasMaxLength(15)
                .HasColumnName("FIJO11");
            entity.Property(e => e.Fijo21)
                .HasMaxLength(15)
                .HasColumnName("FIJO21");
            entity.Property(e => e.Fijo31)
                .HasMaxLength(15)
                .HasColumnName("FIJO31");
            entity.Property(e => e.FormaDePago)
                .HasMaxLength(150)
                .HasColumnName("FORMA DE PAGO");
            entity.Property(e => e.ImporteSub).HasColumnName("IMPORTE_SUB");
            entity.Property(e => e.Limpieza)
                .HasMaxLength(7)
                .HasColumnName("LIMPIEZA");
            entity.Property(e => e.LocalPresupuestado)
                .HasMaxLength(50)
                .HasColumnName("LOCAL PRESUPUESTADO");
            entity.Property(e => e.Localidad)
                .HasMaxLength(42)
                .HasColumnName("LOCALIDAD");
            entity.Property(e => e.LocalidadCliente)
                .HasMaxLength(50)
                .HasColumnName("LOCALIDAD_CLIENTE");
            entity.Property(e => e.MantUnitario)
                .HasColumnType("money")
                .HasColumnName("MANT_UNITARIO");
            entity.Property(e => e.MedioSub)
                .HasMaxLength(50)
                .HasColumnName("MEDIO_SUB");
            entity.Property(e => e.MotivoDenegacion)
                .HasMaxLength(50)
                .HasColumnName("MOTIVO DENEGACION");
            entity.Property(e => e.Movil1)
                .HasMaxLength(15)
                .HasColumnName("MOVIL1");
            entity.Property(e => e.Movil2)
                .HasMaxLength(15)
                .HasColumnName("MOVIL2");
            entity.Property(e => e.Movil3)
                .HasMaxLength(15)
                .HasColumnName("MOVIL3");
            entity.Property(e => e.NCliente)
                .HasMaxLength(4)
                .HasColumnName("n_cliente");
            entity.Property(e => e.NComer)
                .HasMaxLength(50)
                .HasColumnName("N_COMER");
            entity.Property(e => e.NºPresupuesto).HasColumnName("Nº PRESUPUESTO");
            entity.Property(e => e.Observaciones)
                .HasColumnType("ntext")
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.OrigenLlamada)
                .HasMaxLength(5)
                .HasColumnName("ORIGEN LLAMADA");
            entity.Property(e => e.Persona2)
                .HasMaxLength(50)
                .HasColumnName("PERSONA 2");
            entity.Property(e => e.Persona3)
                .HasMaxLength(50)
                .HasColumnName("PERSONA 3");
            entity.Property(e => e.PersonaDeContacto)
                .HasMaxLength(50)
                .HasColumnName("PERSONA DE CONTACTO");
            entity.Property(e => e.PersonaSub)
                .HasMaxLength(50)
                .HasColumnName("PERSONA_SUB");
            entity.Property(e => e.Pintura)
                .HasMaxLength(7)
                .HasColumnName("PINTURA");
            entity.Property(e => e.Precio)
                .HasColumnType("money")
                .HasColumnName("PRECIO");
            entity.Property(e => e.Proteccion)
                .HasMaxLength(7)
                .HasColumnName("PROTECCION");
            entity.Property(e => e.Telefono1)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 1");
            entity.Property(e => e.Telefono2)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 2");
            entity.Property(e => e.Telefono3)
                .HasMaxLength(50)
                .HasColumnName("TELEFONO 3");
            entity.Property(e => e.Vencimiento).HasColumnName("VENCIMIENTO");
            entity.Property(e => e.Via)
                .HasMaxLength(50)
                .HasColumnName("VIA");
        });

        modelBuilder.Entity<Saldo4301>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Saldo430_1");

            entity.Property(e => e.CliCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CLI_Codigo");
            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.FasClave).HasColumnName("FAS_Clave");
            entity.Property(e => e.FasFecEntregaReal)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecEntregaReal");
            entity.Property(e => e.FasFecEntregaTeorica)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecEntregaTeorica");
            entity.Property(e => e.FasFecVtoReal)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecVtoReal");
            entity.Property(e => e.FasFecVtoTeorica)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecVtoTeorica");
            entity.Property(e => e.FasFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAS_Fecha");
            entity.Property(e => e.FasNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAS_Numero");
            entity.Property(e => e.FasSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAS_Serie");
            entity.Property(e => e.FasTotalFinalImpresion).HasColumnName("FAS_TotalFinalImpresion");
        });

        modelBuilder.Entity<Saldo4302>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Saldo430_2");

            entity.Property(e => e.Cliente)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Factura)
                .HasMaxLength(55)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Saldo430P>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Saldo430_P");

            entity.Property(e => e.CliCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CLI_Codigo");
            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.FapClave).HasColumnName("FAP_Clave");
            entity.Property(e => e.FapFecEntregaReal)
                .HasColumnType("datetime")
                .HasColumnName("FAP_FecEntregaReal");
            entity.Property(e => e.FapFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAP_Fecha");
            entity.Property(e => e.FapImporte).HasColumnName("FAP_Importe");
            entity.Property(e => e.FapNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAP_Numero");
            entity.Property(e => e.FapSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAP_Serie");
        });

        modelBuilder.Entity<Saldo430P2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Saldo430_P2");

            entity.Property(e => e.Cliente)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Factura)
                .HasMaxLength(55)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ServiciosMantenimiento>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ServiciosMantenimientos");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Limp).HasColumnName("limp");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Rst).HasColumnName("rst");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Ver).HasColumnName("ver");
        });

        modelBuilder.Entity<ServiciosRp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Servicios_RP");

            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.Importe).HasColumnName("IMPORTE");
            entity.Property(e => e.ParCfDep).HasColumnName("PAR_CF_DEP");
            entity.Property(e => e.ProNombre)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("PRO_Nombre");
            entity.Property(e => e.SerCfPre).HasColumnName("SER_CF_PRE");
            entity.Property(e => e.SerClave).HasColumnName("SER_Clave");
            entity.Property(e => e.SerDireccionServ)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SER_DireccionServ");
            entity.Property(e => e.SerFechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaAlta");
            entity.Property(e => e.SerFechaTerminacion)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaTerminacion");
            entity.Property(e => e.SerLocalidadServ)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SER_LocalidadServ");
            entity.Property(e => e.SerNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SER_Numero");
        });

        modelBuilder.Entity<Ss20000>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("SS_20000");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SsObrasAbierta>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("SS OBRAS ABIERTAS");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo).HasMaxLength(194);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<SsmmObrasAbierta>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("SSMM OBRAS ABIERTAS");

            entity.Property(e => e.AbiertoCerrado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Facturacion).HasColumnType("decimal(20, 2)");
            entity.Property(e => e.HorasNoFact)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("Horas_No_fact");
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Sm)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("SM");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Todo).HasMaxLength(194);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<TActividadesPrecio>(entity =>
        {
            entity.HasKey(e => e.ApClave).HasFillFactor(80);

            entity.ToTable("T_ActividadesPrecio");

            entity.HasIndex(e => e.ApCfAct, "ACT").HasFillFactor(80);

            entity.HasIndex(e => e.ApCfCli, "CLI").HasFillFactor(80);

            entity.Property(e => e.ApClave).HasColumnName("AP_Clave");
            entity.Property(e => e.ApCfAct).HasColumnName("AP_CF_ACT");
            entity.Property(e => e.ApCfCli).HasColumnName("AP_CF_CLI");
            entity.Property(e => e.ApFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("AP_FechaFin");
            entity.Property(e => e.ApFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("AP_FechaInicio");
            entity.Property(e => e.ApPrecio).HasColumnName("AP_Precio");
        });

        modelBuilder.Entity<TAlmacenMovimiento>(entity =>
        {
            entity.HasKey(e => e.AlmClave).HasFillFactor(80);

            entity.ToTable("T_AlmacenMovimientos");

            entity.HasIndex(e => e.AlmCfAlmdestino, "ALMDestino").HasFillFactor(80);

            entity.HasIndex(e => e.AlmCfAlmorigen, "ALMOrigen").HasFillFactor(80);

            entity.HasIndex(e => e.AlmCfPrd, "PRD").HasFillFactor(80);

            entity.HasIndex(e => e.AlmCfFpl, "facturasProductos_linea").HasFillFactor(80);

            entity.HasIndex(e => e.AlmFecha, "fecha").HasFillFactor(80);

            entity.HasIndex(e => new { e.AlmFecha, e.AlmTipoDes }, "fecha_tipodes").HasFillFactor(80);

            entity.HasIndex(e => e.ImpCodAlmacen, "imp_codAlmacen").HasFillFactor(80);

            entity.HasIndex(e => e.ImpCodProducto, "imp_codProducto").HasFillFactor(80);

            entity.HasIndex(e => e.AlmTipo, "tipo").HasFillFactor(80);

            entity.HasIndex(e => e.AlmTipoDes, "tipodes").HasFillFactor(80);

            entity.Property(e => e.AlmClave).HasColumnName("ALM_Clave");
            entity.Property(e => e.AlmCantidad).HasColumnName("ALM_Cantidad");
            entity.Property(e => e.AlmCfAlm).HasColumnName("ALM_CF_ALM");
            entity.Property(e => e.AlmCfAlmdestino).HasColumnName("ALM_CF_ALMDestino");
            entity.Property(e => e.AlmCfAlmorigen).HasColumnName("ALM_CF_ALMOrigen");
            entity.Property(e => e.AlmCfFpl)
                .HasComment("clave de la linea de la factura de productos")
                .HasColumnName("ALM_CF_FPL");
            entity.Property(e => e.AlmCfPpm).HasColumnName("ALM_CF_PPM");
            entity.Property(e => e.AlmCfPpmsp).HasColumnName("ALM_CF_PPMSP");
            entity.Property(e => e.AlmCfPrd).HasColumnName("ALM_CF_PRD");
            entity.Property(e => e.AlmFecha)
                .HasColumnType("datetime")
                .HasColumnName("ALM_Fecha");
            entity.Property(e => e.AlmFechaReg)
                .HasColumnType("datetime")
                .HasColumnName("ALM_FechaReg");
            entity.Property(e => e.AlmPrecio).HasColumnName("ALM_Precio");
            entity.Property(e => e.AlmTipo).HasColumnName("ALM_Tipo");
            entity.Property(e => e.AlmTipoDes)
                .HasMaxLength(25)
                .HasColumnName("ALM_TipoDes");
            entity.Property(e => e.ImpClasemov)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_clasemov");
            entity.Property(e => e.ImpCodAlmacen)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_codAlmacen");
            entity.Property(e => e.ImpCodProducto)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_codProducto");
            entity.Property(e => e.ImpTipomov)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_tipomov");
            entity.Property(e => e.ManClave).HasColumnName("MAN_Clave");
            entity.Property(e => e.SerClave).HasColumnName("SER_Clave");

            entity.HasOne(d => d.AlmCfAlmdestinoNavigation).WithMany(p => p.TAlmacenMovimientoAlmCfAlmdestinoNavigations)
                .HasForeignKey(d => d.AlmCfAlmdestino)
                .HasConstraintName("FK_T_AlmacenMovimientos_T_Almacenes1");

            entity.HasOne(d => d.AlmCfAlmorigenNavigation).WithMany(p => p.TAlmacenMovimientoAlmCfAlmorigenNavigations)
                .HasForeignKey(d => d.AlmCfAlmorigen)
                .HasConstraintName("FK_T_AlmacenMovimientos_T_Almacenes");

            entity.HasOne(d => d.AlmCfPrdNavigation).WithMany(p => p.TAlmacenMovimientos)
                .HasForeignKey(d => d.AlmCfPrd)
                .HasConstraintName("FK_T_AlmacenMovimientos_T_Productos");
        });

        modelBuilder.Entity<TAlmacene>(entity =>
        {
            entity.HasKey(e => e.AlClave).HasFillFactor(80);

            entity.ToTable("T_Almacenes");

            entity.Property(e => e.AlClave).HasColumnName("AL_Clave");
            entity.Property(e => e.AlCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AL_Codigo");
            entity.Property(e => e.AlDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AL_Descripcion");
            entity.Property(e => e.AlmacenAplicacionAnt)
                .HasMaxLength(50)
                .HasColumnName("almacenAplicacionAnt");
            entity.Property(e => e.AlmacenOrigen).HasColumnName("almacenOrigen");
        });

        modelBuilder.Entity<TCliente>(entity =>
        {
            entity.HasKey(e => e.CliClave).HasFillFactor(80);

            entity.ToTable("T_Clientes");

            entity.HasIndex(e => e.CliCfCfp, "CFP").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfCi, "CI").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfCle, "CLE").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfClt, "CLT").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfEm, "EM").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfEti, "ETI").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfIva, "IVA").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfLla, "LLA").HasFillFactor(80);

            entity.HasIndex(e => e.CliCfPro, "PRO").HasFillFactor(80);

            entity.Property(e => e.CliClave).HasColumnName("CLI_Clave");
            entity.Property(e => e.Bic)
                .HasMaxLength(11)
                .HasColumnName("BIC");
            entity.Property(e => e.ClaveimportacionPotenciales)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("claveimportacionPotenciales");
            entity.Property(e => e.CliAlbaran).HasColumnName("CLI_Albaran");
            entity.Property(e => e.CliBanco)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("CLI_Banco");
            entity.Property(e => e.CliCfCfp).HasColumnName("CLI_CF_CFP");
            entity.Property(e => e.CliCfCi).HasColumnName("CLI_CF_CI");
            entity.Property(e => e.CliCfCle).HasColumnName("CLI_CF_CLE");
            entity.Property(e => e.CliCfClt).HasColumnName("CLI_CF_CLT");
            entity.Property(e => e.CliCfEm).HasColumnName("CLI_CF_EM");
            entity.Property(e => e.CliCfEti).HasColumnName("CLI_CF_ETI");
            entity.Property(e => e.CliCfIva).HasColumnName("CLI_CF_IVA");
            entity.Property(e => e.CliCfLla).HasColumnName("CLI_CF_LLA");
            entity.Property(e => e.CliCfPro).HasColumnName("CLI_CF_PRO");
            entity.Property(e => e.CliCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CLI_Codigo");
            entity.Property(e => e.CliCopiasFactura).HasColumnName("CLI_CopiasFactura");
            entity.Property(e => e.CliCuenta)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CLI_Cuenta");
            entity.Property(e => e.CliDc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("CLI_DC");
            entity.Property(e => e.CliDescuento).HasColumnName("CLI_Descuento");
            entity.Property(e => e.CliEmailopt)
                .HasMaxLength(50)
                .HasColumnName("CLI_EMAILOPT");
            entity.Property(e => e.CliFactElectronica).HasColumnName("CLI_FactElectronica");
            entity.Property(e => e.CliFecAlta)
                .HasColumnType("datetime")
                .HasColumnName("CLI_FecAlta");
            entity.Property(e => e.CliFecPrimerContacto)
                .HasColumnType("datetime")
                .HasColumnName("CLI_FecPrimerContacto");
            entity.Property(e => e.CliIban)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CLI_Iban");
            entity.Property(e => e.CliIdioma).HasColumnName("CLI_Idioma");
            entity.Property(e => e.CliNifcif)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CLI_NIFCIF");
            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.CliObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("CLI_Observaciones");
            entity.Property(e => e.CliObservacionesFacturacion)
                .HasMaxLength(1000)
                .HasColumnName("CLI_ObservacionesFacturacion");
            entity.Property(e => e.CliObservacionesPartes)
                .HasMaxLength(1000)
                .HasColumnName("CLI_ObservacionesPartes");
            entity.Property(e => e.CliObservacionesPresupuesto)
                .HasMaxLength(1000)
                .HasColumnName("CLI_ObservacionesPresupuesto");
            entity.Property(e => e.CliPais)
                .HasMaxLength(2)
                .HasDefaultValue("ES")
                .HasColumnName("CLI_Pais");
            entity.Property(e => e.CliReclamacionFact)
                .HasDefaultValue(true)
                .HasColumnName("CLI_ReclamacionFact");
            entity.Property(e => e.CliRetencion).HasColumnName("CLI_Retencion");
            entity.Property(e => e.CliSeguimientoPresupuesto)
                .HasDefaultValue(true)
                .HasColumnName("CLI_SeguimientoPresupuesto");
            entity.Property(e => e.CliSucursal)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("CLI_Sucursal");
            entity.Property(e => e.CliVencimientoEntrega).HasColumnName("CLI_VencimientoEntrega");
            entity.Property(e => e.CliVencimientoPago).HasColumnName("CLI_VencimientoPago");
            entity.Property(e => e.CodEmpImportacion)
                .HasMaxLength(5)
                .HasColumnName("codEmpImportacion");
            entity.Property(e => e.ImpCodanterior)
                .HasMaxLength(10)
                .HasColumnName("imp_codanterior");
            entity.Property(e => e.ImpCodanteriorInt).HasColumnName("imp_codanteriorInt");

            entity.HasOne(d => d.CliCfCfpNavigation).WithMany(p => p.TClientes)
                .HasForeignKey(d => d.CliCfCfp)
                .HasConstraintName("FK_T_Clientes_T_ClientesFormasPago");

            entity.HasOne(d => d.CliCfCltNavigation).WithMany(p => p.TClientes)
                .HasForeignKey(d => d.CliCfClt)
                .HasConstraintName("FK_T_Clientes_T_ClientesTipos");

            entity.HasOne(d => d.CliCfEmNavigation).WithMany(p => p.TClientes)
                .HasForeignKey(d => d.CliCfEm)
                .HasConstraintName("FK_T_Clientes_T_Empleados");

            entity.HasOne(d => d.CliCfProNavigation).WithMany(p => p.TClientes)
                .HasForeignKey(d => d.CliCfPro)
                .HasConstraintName("FK_T_Clientes_T_Propietarios");
        });

        modelBuilder.Entity<TClientesCodigo>(entity =>
        {
            entity.HasKey(e => e.CcRealA).HasFillFactor(80);

            entity.ToTable("T_ClientesCodigos");

            entity.Property(e => e.CcRealA)
                .ValueGeneratedNever()
                .HasColumnName("CC_RealA");
            entity.Property(e => e.CcPotencial).HasColumnName("CC_Potencial");
            entity.Property(e => e.CcRealB).HasColumnName("CC_RealB");
        });

        modelBuilder.Entity<TClientesContacto>(entity =>
        {
            entity.HasKey(e => e.ClcClave).HasFillFactor(80);

            entity.ToTable("T_ClientesContactos");

            entity.HasIndex(e => e.ClcCfCdr, "CDR").HasFillFactor(80);

            entity.HasIndex(e => e.ClcEnActivo, "activo").HasFillFactor(80);

            entity.HasIndex(e => e.ClcFiscal, "fiscal").HasFillFactor(80);

            entity.HasIndex(e => e.ImpNombreApellidos, "impnombreape").HasFillFactor(80);

            entity.Property(e => e.ClcClave).HasColumnName("CLC_Clave");
            entity.Property(e => e.ClcApellidos)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CLC_Apellidos");
            entity.Property(e => e.ClcCargo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Cargo");
            entity.Property(e => e.ClcCfCdr).HasColumnName("CLC_CF_CDR");
            entity.Property(e => e.ClcCobros).HasColumnName("CLC_Cobros");
            entity.Property(e => e.ClcComercial).HasColumnName("CLC_Comercial");
            entity.Property(e => e.ClcDocumentacion)
                .HasMaxLength(30)
                .HasColumnName("CLC_Documentacion");
            entity.Property(e => e.ClcEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Email");
            entity.Property(e => e.ClcEnActivo).HasColumnName("CLC_EnActivo");
            entity.Property(e => e.ClcEtiqueta)
                .HasMaxLength(50)
                .HasColumnName("CLC_Etiqueta");
            entity.Property(e => e.ClcFacturas).HasColumnName("CLC_Facturas");
            entity.Property(e => e.ClcFacturasPpal).HasColumnName("CLC_FacturasPpal");
            entity.Property(e => e.ClcFax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Fax");
            entity.Property(e => e.ClcFiscal).HasColumnName("CLC_Fiscal");
            entity.Property(e => e.ClcMovil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Movil");
            entity.Property(e => e.ClcNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Nombre");
            entity.Property(e => e.ClcObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("CLC_Observaciones");
            entity.Property(e => e.ClcQuiereFactura).HasColumnName("CLC_QuiereFactura");
            entity.Property(e => e.ClcQuiereFotos).HasColumnName("CLC_QuiereFotos");
            entity.Property(e => e.ClcTelefono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Telefono");
            entity.Property(e => e.ClcTelefono2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Telefono2");
            entity.Property(e => e.ImpClaveAnterior).HasColumnName("imp_claveAnterior");
            entity.Property(e => e.ImpIdContacto).HasColumnName("imp_idContacto");
            entity.Property(e => e.ImpNombreApellidos)
                .HasMaxLength(200)
                .HasColumnName("imp_nombreApellidos");
            entity.Property(e => e.Noquieremailing)
                .HasDefaultValue(false)
                .HasColumnName("noquieremailing");

            entity.HasOne(d => d.ClcCfCdrNavigation).WithMany(p => p.TClientesContactos)
                .HasForeignKey(d => d.ClcCfCdr)
                .HasConstraintName("FK_T_ClientesContactos_T_ClientesDirecciones");
        });

        modelBuilder.Entity<TClientesDescuento>(entity =>
        {
            entity.HasKey(e => e.CldClave).HasFillFactor(80);

            entity.ToTable("T_ClientesDescuentos");

            entity.HasIndex(e => e.CldCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => e.CldCfPrd, "PRD").HasFillFactor(80);

            entity.Property(e => e.CldClave).HasColumnName("CLD_Clave");
            entity.Property(e => e.CldCfCli).HasColumnName("CLD_CF_CLI");
            entity.Property(e => e.CldCfPrd).HasColumnName("CLD_CF_PRD");
            entity.Property(e => e.CldDescuento)
                .HasColumnType("decimal(10, 0)")
                .HasColumnName("CLD_Descuento");
            entity.Property(e => e.CldPrecio)
                .HasColumnType("money")
                .HasColumnName("CLD_Precio");

            entity.HasOne(d => d.CldCfCliNavigation).WithMany(p => p.TClientesDescuentos)
                .HasForeignKey(d => d.CldCfCli)
                .HasConstraintName("FK_T_ClientesDescuentos_T_Clientes");
        });

        modelBuilder.Entity<TClientesDireccione>(entity =>
        {
            entity.HasKey(e => e.CdrClave).HasFillFactor(80);

            entity.ToTable("T_ClientesDirecciones");

            entity.HasIndex(e => e.CdrCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => e.CdrCfPr, "RR").HasFillFactor(80);

            entity.HasIndex(e => e.CdrCfTv, "TV").HasFillFactor(80);

            entity.HasIndex(e => e.CdrPrincipal, "principao").HasFillFactor(80);

            entity.Property(e => e.CdrClave).HasColumnName("CDR_Clave");
            entity.Property(e => e.CdrCfCli).HasColumnName("CDR_CF_CLI");
            entity.Property(e => e.CdrCfPr).HasColumnName("CDR_CF_PR");
            entity.Property(e => e.CdrCfTv).HasColumnName("CDR_CF_TV");
            entity.Property(e => e.CdrCp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CDR_CP");
            entity.Property(e => e.CdrFax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CDR_Fax");
            entity.Property(e => e.CdrLocalidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CDR_Localidad");
            entity.Property(e => e.CdrMovil)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CDR_Movil");
            entity.Property(e => e.CdrNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CDR_Nombre");
            entity.Property(e => e.CdrNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CDR_Numero");
            entity.Property(e => e.CdrObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("CDR_Observaciones");
            entity.Property(e => e.CdrPiso)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CDR_Piso");
            entity.Property(e => e.CdrPrincipal).HasColumnName("CDR_Principal");
            entity.Property(e => e.CdrTelefono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CDR_Telefono");
            entity.Property(e => e.CodClienteImportacion)
                .HasMaxLength(10)
                .HasColumnName("codCliente_importacion");
            entity.Property(e => e.NombreClienteImportacion)
                .HasMaxLength(150)
                .HasColumnName("nombreCliente_importacion");
            entity.Property(e => e.TipoViaImportacion)
                .HasMaxLength(10)
                .HasColumnName("tipoVia_importacion");
        });

        modelBuilder.Entity<TClientesEstado>(entity =>
        {
            entity.HasKey(e => e.CleClave).HasFillFactor(80);

            entity.ToTable("T_ClientesEstados");

            entity.Property(e => e.CleClave).HasColumnName("CLE_Clave");
            entity.Property(e => e.CleDescripcion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CLE_Descripcion");
        });

        modelBuilder.Entity<TClientesFormasPago>(entity =>
        {
            entity.HasKey(e => e.CfpClave).HasFillFactor(80);

            entity.ToTable("T_ClientesFormasPago");

            entity.Property(e => e.CfpClave).HasColumnName("CFP_Clave");
            entity.Property(e => e.CfpBanco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CFP_Banco");
            entity.Property(e => e.CfpCc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CFP_CC");
            entity.Property(e => e.CfpCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CFP_Codigo");
            entity.Property(e => e.CfpCpbanco)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CFP_CPBanco");
            entity.Property(e => e.CfpDcbanco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CFP_DCBanco");
            entity.Property(e => e.CfpDiasEntreVtos).HasColumnName("CFP_DiasEntreVtos");
            entity.Property(e => e.CfpDiasPrimerVto).HasColumnName("CFP_DiasPrimerVto");
            entity.Property(e => e.CfpDiasVencimiento).HasColumnName("CFP_DiasVencimiento");
            entity.Property(e => e.CfpDiasVtoEntrega).HasColumnName("CFP_DiasVtoEntrega");
            entity.Property(e => e.CfpDirBanco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CFP_DirBanco");
            entity.Property(e => e.CfpFpelectronico)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("CFP_FPElectronico");
            entity.Property(e => e.CfpMunicipioBanco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CFP_MunicipioBanco");
            entity.Property(e => e.CfpNumDocumentos)
                .HasDefaultValue(1)
                .HasColumnName("CFP_NumDocumentos");
            entity.Property(e => e.CfpObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("CFP_Observaciones");
            entity.Property(e => e.CfpProliser)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CFP_Proliser");
            entity.Property(e => e.CfpTieneVencimiento).HasColumnName("CFP_TieneVencimiento");
            entity.Property(e => e.CfpTipoPago)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CFP_TipoPago");
        });

        modelBuilder.Entity<TClientesTipo>(entity =>
        {
            entity.HasKey(e => e.CltClave).HasFillFactor(80);

            entity.ToTable("T_ClientesTipos");

            entity.Property(e => e.CltClave).HasColumnName("CLT_Clave");
            entity.Property(e => e.CltCodigo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CLT_Codigo");
            entity.Property(e => e.CltDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLT_Descripcion");
        });

        modelBuilder.Entity<TCombinacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Combin__3214EC27308011DF");

            entity.ToTable("T_Combinacion");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Apoderado)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APODERADO");
            entity.Property(e => e.AppPresto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APP_Presto");
            entity.Property(e => e.Cif)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CIF");
            entity.Property(e => e.CiudadNotario)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CIUDAD_NOTARIO");
            entity.Property(e => e.DireccionEnvio)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DIRECCION_ENVIO");
            entity.Property(e => e.DireccionObra)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DIRECCION_OBRA");
            entity.Property(e => e.Dni)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DNI");
            entity.Property(e => e.Dni2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DNI2");
            entity.Property(e => e.DomicilioFiscal)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DOMICILIO_FISCAL");
            entity.Property(e => e.FechaContrato).HasColumnType("datetime");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.FechaPoder)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_PODER");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FormatoEnvio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NombreFirma)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Firma");
            entity.Property(e => e.NombreSubcontrata)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_subcontrata");
            entity.Property(e => e.Penalizacion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Prov)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PROV");
            entity.Property(e => e.Retencion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("RETENCION");
            entity.Property(e => e.Servicio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SERVICIO");
            entity.Property(e => e.Tipo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<TContrato>(entity =>
        {
            entity.HasKey(e => e.CtoClave).HasFillFactor(80);

            entity.ToTable("T_Contratos");

            entity.HasIndex(e => e.CtoCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => e.CtoCfPre, "PRE").HasFillFactor(80);

            entity.HasIndex(e => e.CtoCfPrv, "PRV").HasFillFactor(80);

            entity.Property(e => e.CtoClave).HasColumnName("CTO_Clave");
            entity.Property(e => e.CtoCfCli).HasColumnName("CTO_CF_CLI");
            entity.Property(e => e.CtoCfPre).HasColumnName("CTO_CF_PRE");
            entity.Property(e => e.CtoCfPrv).HasColumnName("CTO_CF_PRV");
            entity.Property(e => e.CtoCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CTO_Codigo");
            entity.Property(e => e.CtoFechaEnvio)
                .HasColumnType("datetime")
                .HasColumnName("CTO_FechaEnvio");
            entity.Property(e => e.CtoFechaFirma)
                .HasColumnType("datetime")
                .HasColumnName("CTO_FechaFirma");
            entity.Property(e => e.CtoFechaFirmaProliser)
                .HasColumnType("datetime")
                .HasColumnName("CTO_FechaFirmaProliser");
            entity.Property(e => e.CtoFechaRecepcion)
                .HasColumnType("datetime")
                .HasColumnName("CTO_FechaRecepcion");
            entity.Property(e => e.CtoObservaciones)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("CTO_Observaciones");
        });

        modelBuilder.Entity<TContratosSql>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Contra__3214EC2726D3BFF6");

            entity.ToTable("T_ContratosSQL");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Anexo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ClausulaRetencion)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Clausula_Retencion");
            entity.Property(e => e.Contacto)
                .HasMaxLength(7500)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ContratoEnviadoPor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Contrato_Enviado_Por");
            entity.Property(e => e.DireccionEnvioContrato)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Direccion_envio_contrato");
            entity.Property(e => e.DireccionEnvioDocumentacion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Direccion_envio_documentacion");
            entity.Property(e => e.DocumentacionEnviadoPor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Documentacion_Enviado_Por");
            entity.Property(e => e.DocumentoContrato)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Documento_Contrato");
            entity.Property(e => e.Empresa)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaContrato)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Contrato");
            entity.Property(e => e.FechaEnvioAcliente)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Envio_ACliente");
            entity.Property(e => e.FechaEnvioDocumentacion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Envio_Documentacion");
            entity.Property(e => e.FechaFirmaCliente)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Firma_Cliente");
            entity.Property(e => e.FechaFirmaProliser)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Firma_Proliser");
            entity.Property(e => e.FechaRecepcionOriginal)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_recepcion_original");
            entity.Property(e => e.FormatoEnvioContrato)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Formato_Envio_Contrato");
            entity.Property(e => e.FormatoEnvioDocumentacion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Formato_envio_documentacion");
            entity.Property(e => e.Numero)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Obra)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Presupuesto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Reclamacion).HasColumnType("datetime");
            entity.Property(e => e.Retencion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Servicio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TipoTrabajo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Tipo_trabajo");
        });

        modelBuilder.Entity<TControlAlmacen>(entity =>
        {
            entity.HasKey(e => e.CalClave).HasFillFactor(80);

            entity.ToTable("T_ControlAlmacen");

            entity.HasIndex(e => e.CalCfAl, "AL").HasFillFactor(80);

            entity.HasIndex(e => e.CalCfPrd, "PRD").HasFillFactor(80);

            entity.HasIndex(e => new { e.CalCfAl, e.CalCfPrd }, "almacenProducto")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.CalClave).HasColumnName("CAL_Clave");
            entity.Property(e => e.CalCantidad).HasColumnName("CAL_Cantidad");
            entity.Property(e => e.CalCfAl).HasColumnName("CAL_CF_AL");
            entity.Property(e => e.CalCfPrd).HasColumnName("CAL_CF_PRD");
            entity.Property(e => e.CalFecha)
                .HasColumnType("datetime")
                .HasColumnName("CAL_fecha");
            entity.Property(e => e.CalTipo).HasColumnName("CAL_tipo");

            entity.HasOne(d => d.CalCfAlNavigation).WithMany(p => p.TControlAlmacens)
                .HasForeignKey(d => d.CalCfAl)
                .HasConstraintName("FK_T_ControlAlmacen_T_Almacenes");

            entity.HasOne(d => d.CalCfPrdNavigation).WithMany(p => p.TControlAlmacens)
                .HasForeignKey(d => d.CalCfPrd)
                .HasConstraintName("FK_T_ControlAlmacen_T_Productos");
        });

        modelBuilder.Entity<TCostesGastosDepartamento>(entity =>
        {
            entity.HasKey(e => e.CgdClave).HasFillFactor(80);

            entity.ToTable("T_CostesGastosDepartamento");

            entity.HasIndex(e => e.CgdCfDep, "DEP").HasFillFactor(80);

            entity.HasIndex(e => new { e.CgdFechaInicio, e.CgdFechaFin }, "fechas").HasFillFactor(80);

            entity.Property(e => e.CgdClave).HasColumnName("CGD_Clave");
            entity.Property(e => e.CgdCfDep).HasColumnName("CGD_CF_DEP");
            entity.Property(e => e.CgdFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("CGD_FechaFin");
            entity.Property(e => e.CgdFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("CGD_FechaInicio");
            entity.Property(e => e.CgdPorcentaje).HasColumnName("CGD_Porcentaje");
        });

        modelBuilder.Entity<TCostesGastosGenerale>(entity =>
        {
            entity.HasKey(e => e.CggClave).HasFillFactor(80);

            entity.ToTable("T_CostesGastosGenerales");

            entity.HasIndex(e => new { e.CggFechaInicio, e.CggFechaFin }, "fechas").HasFillFactor(80);

            entity.Property(e => e.CggClave).HasColumnName("CGG_Clave");
            entity.Property(e => e.CggFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("CGG_FechaFin");
            entity.Property(e => e.CggFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("CGG_FechaInicio");
            entity.Property(e => e.CggPorcentaje).HasColumnName("CGG_Porcentaje");
        });

        modelBuilder.Entity<TDepartamento>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_Departamentos");

            entity.Property(e => e.DepClave).HasColumnName("DEP_Clave");
            entity.Property(e => e.DepCodigo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEP_Codigo");
            entity.Property(e => e.DepDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEP_Descripcion");
        });

        modelBuilder.Entity<TDepartamentosTurno>(entity =>
        {
            entity.HasKey(e => e.DetClave)
                .HasName("PK_Departamentos_Turnos")
                .HasFillFactor(80);

            entity.ToTable("T_DepartamentosTurnos");

            entity.HasIndex(e => e.DetCfDep, "DEP").HasFillFactor(80);

            entity.Property(e => e.DetClave).HasColumnName("DET_Clave");
            entity.Property(e => e.DetCfDep).HasColumnName("DET_CF_DEP");
            entity.Property(e => e.DetCodigo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DET_Codigo");
            entity.Property(e => e.DetDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DET_Descripcion");
            entity.Property(e => e.DetHd)
                .HasDefaultValue(0)
                .HasColumnName("DET_HD");
            entity.Property(e => e.DetHdm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HDm");
            entity.Property(e => e.DetHj)
                .HasDefaultValue(0)
                .HasColumnName("DET_HJ");
            entity.Property(e => e.DetHjm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HJm");
            entity.Property(e => e.DetHl)
                .HasDefaultValue(0)
                .HasColumnName("DET_HL");
            entity.Property(e => e.DetHlm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HLm");
            entity.Property(e => e.DetHm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HM");
            entity.Property(e => e.DetHmi)
                .HasDefaultValue(0)
                .HasColumnName("DET_HMI");
            entity.Property(e => e.DetHmim)
                .HasDefaultValue(0)
                .HasColumnName("DET_HMIm");
            entity.Property(e => e.DetHmm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HMm");
            entity.Property(e => e.DetHs)
                .HasDefaultValue(0)
                .HasColumnName("DET_HS");
            entity.Property(e => e.DetHsm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HSm");
            entity.Property(e => e.DetHv)
                .HasDefaultValue(0)
                .HasColumnName("DET_HV");
            entity.Property(e => e.DetHvm)
                .HasDefaultValue(0)
                .HasColumnName("DET_HVm");
        });

        modelBuilder.Entity<TDossier>(entity =>
        {
            entity.HasKey(e => e.DssId).HasFillFactor(80);

            entity.ToTable("T_Dossier");

            entity.Property(e => e.DssId)
                .ValueGeneratedNever()
                .HasColumnName("DSS_ID");
            entity.Property(e => e.DssDepartamento).HasColumnName("DSS_DEPARTAMENTO");
            entity.Property(e => e.DssNombre)
                .HasMaxLength(30)
                .IsFixedLength()
                .HasColumnName("DSS_NOMBRE");
            entity.Property(e => e.DssRuta)
                .HasMaxLength(250)
                .IsFixedLength()
                .HasColumnName("DSS_RUTA");
        });

        modelBuilder.Entity<TEmpleado>(entity =>
        {
            entity.HasKey(e => e.EmClave).HasFillFactor(80);

            entity.ToTable("T_Empleados");

            entity.HasIndex(e => e.EmCfDep, "DEP").HasFillFactor(80);

            entity.HasIndex(e => e.EmCfDet, "DET").HasFillFactor(80);

            entity.HasIndex(e => e.EmCfPa, "PA").HasFillFactor(80);

            entity.HasIndex(e => e.EmCfPer, "PER").HasFillFactor(80);

            entity.HasIndex(e => e.EmCfPr, "PR").HasFillFactor(80);

            entity.HasIndex(e => e.EmCodigo, "codigo").HasFillFactor(80);

            entity.Property(e => e.EmClave).HasColumnName("EM_Clave");
            entity.Property(e => e.EmApellidos)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Apellidos");
            entity.Property(e => e.EmBanco)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Banco");
            entity.Property(e => e.EmBotas)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Botas");
            entity.Property(e => e.EmCalle)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Calle");
            entity.Property(e => e.EmCamiseta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Camiseta");
            entity.Property(e => e.EmCargo)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Cargo");
            entity.Property(e => e.EmCarnet)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EM_Carnet");
            entity.Property(e => e.EmCc)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_CC");
            entity.Property(e => e.EmCfDep).HasColumnName("EM_CF_DEP");
            entity.Property(e => e.EmCfDet).HasColumnName("EM_CF_DET");
            entity.Property(e => e.EmCfPa).HasColumnName("EM_CF_PA");
            entity.Property(e => e.EmCfPer).HasColumnName("EM_CF_PER");
            entity.Property(e => e.EmCfPr).HasColumnName("EM_CF_PR");
            entity.Property(e => e.EmChaleco)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Chaleco");
            entity.Property(e => e.EmChaqueta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Chaqueta");
            entity.Property(e => e.EmCodigo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Codigo");
            entity.Property(e => e.EmComercial).HasColumnName("EM_Comercial");
            entity.Property(e => e.EmCp)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_CP");
            entity.Property(e => e.EmDirBanco)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_DirBanco");
            entity.Property(e => e.EmDni)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_DNI");
            entity.Property(e => e.EmEmail)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("EM_Email");
            entity.Property(e => e.EmEstadoCivil)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_EstadoCivil");
            entity.Property(e => e.EmFcarnet)
                .HasColumnType("datetime")
                .HasColumnName("EM_FCarnet");
            entity.Property(e => e.EmFecAlta)
                .HasColumnType("datetime")
                .HasColumnName("EM_FecAlta");
            entity.Property(e => e.EmFecBaja)
                .HasColumnType("datetime")
                .HasColumnName("EM_FecBaja");
            entity.Property(e => e.EmFecNac)
                .HasColumnType("datetime")
                .HasColumnName("EM_FecNac");
            entity.Property(e => e.EmFecUltimaRenov)
                .HasColumnType("datetime")
                .HasColumnName("EM_FecUltimaRenov");
            entity.Property(e => e.EmForro)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Forro");
            entity.Property(e => e.EmFoto)
                .HasMaxLength(5000)
                .IsUnicode(false)
                .HasColumnName("EM_Foto");
            entity.Property(e => e.EmFotoCrystal)
                .HasColumnType("image")
                .HasColumnName("EM_FotoCrystal");
            entity.Property(e => e.EmHijos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Hijos");
            entity.Property(e => e.EmLocalidad)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EM_Localidad");
            entity.Property(e => e.EmMedicion).HasColumnName("EM_Medicion");
            entity.Property(e => e.EmMono)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Mono");
            entity.Property(e => e.EmMovil)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EM_Movil");
            entity.Property(e => e.EmNombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EM_Nombre");
            entity.Property(e => e.EmNss)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Nss");
            entity.Property(e => e.EmNumero)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Numero");
            entity.Property(e => e.EmObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("EM_Observaciones");
            entity.Property(e => e.EmPantalon)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Pantalon");
            entity.Property(e => e.EmPassword)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Password");
            entity.Property(e => e.EmPiso)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Piso");
            entity.Property(e => e.EmRellenaParte).HasColumnName("EM_Rellena_Parte");
            entity.Property(e => e.EmTecnico)
                .HasDefaultValue(false)
                .HasColumnName("EM_Tecnico");
            entity.Property(e => e.EmTelefono1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EM_Telefono1");
            entity.Property(e => e.EmTelefono2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EM_Telefono2");
            entity.Property(e => e.EmTipoVia).HasColumnName("EM_TipoVia");
            entity.Property(e => e.EmTrajeAgua)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_TrajeAgua");
            entity.Property(e => e.EmUsuario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EM_Usuario");
            entity.Property(e => e.ImpCodigonum).HasColumnName("imp_codigonum");

            entity.HasOne(d => d.EmCfPerNavigation).WithMany(p => p.TEmpleados)
                .HasForeignKey(d => d.EmCfPer)
                .HasConstraintName("FK_T_Empleados_T_Perfiles");
        });

        modelBuilder.Entity<TEmpleadosCoste>(entity =>
        {
            entity.HasKey(e => e.EmcClave).HasFillFactor(80);

            entity.ToTable("T_EmpleadosCostes");

            entity.HasIndex(e => e.EmcCfEm, "EM").HasFillFactor(80);

            entity.Property(e => e.EmcClave).HasColumnName("EMC_Clave");
            entity.Property(e => e.EmcCfEm).HasColumnName("EMC_CF_EM");
            entity.Property(e => e.EmcFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("EMC_FechaFin");
            entity.Property(e => e.EmcFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("EMC_FechaInicio");
            entity.Property(e => e.EmcHoraExtra)
                .HasColumnType("money")
                .HasColumnName("EMC_HoraExtra");
            entity.Property(e => e.EmcHoraNormal)
                .HasColumnType("money")
                .HasColumnName("EMC_HoraNormal");

            entity.HasOne(d => d.EmcCfEmNavigation).WithMany(p => p.TEmpleadosCostes)
                .HasForeignKey(d => d.EmcCfEm)
                .HasConstraintName("FK_T_EmpleadosCostes_T_Empleados");
        });

        modelBuilder.Entity<TEpi>(entity =>
        {
            entity.HasKey(e => e.EpiClave)
                .HasName("PK_Epis")
                .HasFillFactor(80);

            entity.ToTable("T_Epis");

            entity.Property(e => e.EpiClave).HasColumnName("EPI_Clave");
            entity.Property(e => e.EpiCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EPI_Codigo");
            entity.Property(e => e.EpiCoste).HasColumnName("EPI_Coste");
            entity.Property(e => e.EpiDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EPI_Descripcion");
            entity.Property(e => e.EpiNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EPI_Nombre");
            entity.Property(e => e.EpiOrigen).HasColumnName("EPI_Origen");
            entity.Property(e => e.EpiStockMin).HasColumnName("EPI_StockMin");
            entity.Property(e => e.EpiTipo).HasColumnName("EPI_Tipo");
        });

        modelBuilder.Entity<TEtiqueta>(entity =>
        {
            entity.HasKey(e => e.EtiClave).HasFillFactor(80);

            entity.ToTable("T_Etiquetas");

            entity.Property(e => e.EtiClave).HasColumnName("ETI_Clave");
            entity.Property(e => e.EtiCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ETI_Codigo");
            entity.Property(e => e.EtiDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ETI_Descripcion");
        });

        modelBuilder.Entity<TEvento>(entity =>
        {
            entity.HasKey(e => e.EveClave).HasFillFactor(80);

            entity.ToTable("T_Eventos");

            entity.Property(e => e.EveClave).HasColumnName("EVE_Clave");
            entity.Property(e => e.EveCfCli).HasColumnName("EVE_CF_CLI");
            entity.Property(e => e.EveCfEmfrom).HasColumnName("EVE_CF_EMFrom");
            entity.Property(e => e.EveCfEmto).HasColumnName("EVE_CF_EMTo");
            entity.Property(e => e.EveCfPre).HasColumnName("EVE_CF_PRE");
            entity.Property(e => e.EveContacto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVE_Contacto");
            entity.Property(e => e.EveEmail)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("EVE_EMail");
            entity.Property(e => e.EveFechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("EVE_FechaAlta");
            entity.Property(e => e.EveFechaDesde)
                .HasColumnType("datetime")
                .HasColumnName("EVE_FechaDesde");
            entity.Property(e => e.EveFechaHasta)
                .HasColumnType("datetime")
                .HasColumnName("EVE_FechaHasta");
            entity.Property(e => e.EveLeido).HasColumnName("EVE_Leido");
            entity.Property(e => e.EveMovil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVE_Movil");
            entity.Property(e => e.EveNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EVE_Nombre");
            entity.Property(e => e.EveNuevo).HasColumnName("EVE_Nuevo");
            entity.Property(e => e.EvePrioridad).HasColumnName("EVE_Prioridad");
            entity.Property(e => e.EveRealizado).HasColumnName("EVE_Realizado");
            entity.Property(e => e.EveTexto)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("EVE_Texto");
            entity.Property(e => e.EveTipoEvento).HasColumnName("EVE_TipoEvento");
            entity.Property(e => e.EveTipoLlamada)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVE_TipoLlamada");
            entity.Property(e => e.EveTlf1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVE_Tlf1");
            entity.Property(e => e.EveTlf2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVE_Tlf2");
            entity.Property(e => e.ImpCodpara)
                .HasMaxLength(50)
                .HasColumnName("imp_codpara");
            entity.Property(e => e.ImpId).HasColumnName("imp_id");
            entity.Property(e => e.ImpNombrefrom)
                .HasMaxLength(50)
                .HasColumnName("imp_nombrefrom");
        });

        modelBuilder.Entity<TEventosHistorial>(entity =>
        {
            entity.HasKey(e => e.EvhClave).HasFillFactor(80);

            entity.ToTable("T_EventosHistorial");

            entity.HasIndex(e => e.EvhCfEmfrom, "EMFrom").HasFillFactor(80);

            entity.HasIndex(e => e.EvhCfEmto, "EMTo").HasFillFactor(80);

            entity.Property(e => e.EvhClave).HasColumnName("EVH_Clave");
            entity.Property(e => e.EvhCfCli).HasColumnName("EVH_CF_CLI");
            entity.Property(e => e.EvhCfEmfrom).HasColumnName("EVH_CF_EMFrom");
            entity.Property(e => e.EvhCfEmto).HasColumnName("EVH_CF_EMTo");
            entity.Property(e => e.EvhCfPre).HasColumnName("EVH_CF_PRE");
            entity.Property(e => e.EvhContacto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVH_Contacto");
            entity.Property(e => e.EvhEmail)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("EVH_EMail");
            entity.Property(e => e.EvhFechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("EVH_FechaAlta");
            entity.Property(e => e.EvhFechaDesde)
                .HasColumnType("datetime")
                .HasColumnName("EVH_FechaDesde");
            entity.Property(e => e.EvhFechaHasta)
                .HasColumnType("datetime")
                .HasColumnName("EVH_FechaHasta");
            entity.Property(e => e.EvhLeido).HasColumnName("EVH_Leido");
            entity.Property(e => e.EvhMovil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVH_Movil");
            entity.Property(e => e.EvhNombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EVH_Nombre");
            entity.Property(e => e.EvhPrioridad).HasColumnName("EVH_Prioridad");
            entity.Property(e => e.EvhRealizado).HasColumnName("EVH_Realizado");
            entity.Property(e => e.EvhTexto)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("EVH_Texto");
            entity.Property(e => e.EvhTipoEvento).HasColumnName("EVH_TipoEvento");
            entity.Property(e => e.EvhTipoLlamada)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVH_TipoLlamada");
            entity.Property(e => e.EvhTlf1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVH_Tlf1");
            entity.Property(e => e.EvhTlf2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EVH_Tlf2");
            entity.Property(e => e.ImpCodpara)
                .HasMaxLength(50)
                .HasColumnName("imp_codpara");
            entity.Property(e => e.ImpId).HasColumnName("imp_id");
            entity.Property(e => e.ImpNombrefrom)
                .HasMaxLength(50)
                .HasColumnName("imp_nombrefrom");
        });

        modelBuilder.Entity<TFacturasProducto>(entity =>
        {
            entity.HasKey(e => e.FapClave).HasFillFactor(80);

            entity.ToTable("T_FacturasProductos");

            entity.HasIndex(e => e.FapCfCfp, "CFP").HasFillFactor(80);

            entity.HasIndex(e => e.FapCfCi, "CI").HasFillFactor(80);

            entity.HasIndex(e => e.FapCfClcfactura, "CLCFactura").HasFillFactor(80);

            entity.HasIndex(e => e.FapCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => new { e.FapClave, e.FapFecha }, "FAP_Clave+FAP_fecha").HasFillFactor(80);

            entity.HasIndex(e => e.FapCfFpi, "FPI").HasFillFactor(80);

            entity.HasIndex(e => e.FapFecha, "fecha").HasFillFactor(80);

            entity.HasIndex(e => e.FapNumero, "numero").HasFillFactor(80);

            entity.HasIndex(e => e.FapPagada, "pagada").HasFillFactor(80);

            entity.HasIndex(e => e.FapFecVtoReal, "vtoReal").HasFillFactor(80);

            entity.Property(e => e.FapClave).HasColumnName("FAP_Clave");
            entity.Property(e => e.FapBaseImponible).HasColumnName("FAP_BaseImponible");
            entity.Property(e => e.FapCfCfp).HasColumnName("FAP_CF_CFP");
            entity.Property(e => e.FapCfCi).HasColumnName("FAP_CF_CI");
            entity.Property(e => e.FapCfClcfactura).HasColumnName("FAP_CF_CLCFactura");
            entity.Property(e => e.FapCfCli).HasColumnName("FAP_CF_CLI");
            entity.Property(e => e.FapCfFpi).HasColumnName("FAP_CF_FPI");
            entity.Property(e => e.FapComentario)
                .HasMaxLength(100)
                .HasColumnName("FAP_Comentario");
            entity.Property(e => e.FapConcepto)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("FAP_Concepto");
            entity.Property(e => e.FapContactoMercancia)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FAP_ContactoMercancia");
            entity.Property(e => e.FapCreadoPdf).HasColumnName("FAP_creadoPDF");
            entity.Property(e => e.FapDtoProntoPago).HasColumnName("FAP_DtoProntoPago");
            entity.Property(e => e.FapEnContabilidad).HasColumnName("FAP_EnContabilidad");
            entity.Property(e => e.FapFecEntregaReal)
                .HasColumnType("datetime")
                .HasColumnName("FAP_FecEntregaReal");
            entity.Property(e => e.FapFecEntregaTeorica)
                .HasColumnType("datetime")
                .HasColumnName("FAP_FecEntregaTeorica");
            entity.Property(e => e.FapFecRecepcion)
                .HasColumnType("datetime")
                .HasColumnName("FAP_FecRecepcion");
            entity.Property(e => e.FapFecVtoReal)
                .HasColumnType("datetime")
                .HasColumnName("FAP_FecVtoReal");
            entity.Property(e => e.FapFecVtoTeorica)
                .HasColumnType("datetime")
                .HasColumnName("FAP_FecVtoTeorica");
            entity.Property(e => e.FapFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAP_Fecha");
            entity.Property(e => e.FapImporte).HasColumnName("FAP_Importe");
            entity.Property(e => e.FapImputaConta).HasColumnName("FAP_ImputaConta");
            entity.Property(e => e.FapIva).HasColumnName("FAP_IVA");
            entity.Property(e => e.FapNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAP_Numero");
            entity.Property(e => e.FapPagada)
                .HasDefaultValue(false)
                .HasColumnName("FAP_Pagada");
            entity.Property(e => e.FapSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAP_Serie");
            entity.Property(e => e.ImpClientecodigo)
                .HasMaxLength(15)
                .HasColumnName("imp_clientecodigo");
            entity.Property(e => e.ImpContactonombre)
                .HasMaxLength(150)
                .HasColumnName("imp_contactonombre");
            entity.Property(e => e.ImpFormapago)
                .HasMaxLength(10)
                .HasColumnName("imp_formapago");
            entity.Property(e => e.ImpIva).HasColumnName("imp_iva");
            entity.Property(e => e.ImpNpedido)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("imp_npedido");
            entity.Property(e => e.ImpNumeroletrafactura)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_numeroletrafactura");
            entity.Property(e => e.ImpOtro1)
                .HasMaxLength(100)
                .HasColumnName("imp_otro1");
            entity.Property(e => e.ImpTotalfacturaprod).HasColumnName("imp_totalfacturaprod");
        });

        modelBuilder.Entity<TFacturasProductosLinea>(entity =>
        {
            entity.HasKey(e => e.FplClave).HasFillFactor(80);

            entity.ToTable("T_FacturasProductosLineas");

            entity.HasIndex(e => e.FplCfCi, "CI").HasFillFactor(80);

            entity.HasIndex(e => e.FplCfFap, "FAP").HasFillFactor(80);

            entity.HasIndex(e => e.FplCfFpi, "FPI").HasFillFactor(80);

            entity.HasIndex(e => e.FplCfPrd, "PRD").HasFillFactor(80);

            entity.Property(e => e.FplClave).HasColumnName("FPL_Clave");
            entity.Property(e => e.FplBaseImponible).HasColumnName("FPL_BaseImponible");
            entity.Property(e => e.FplCfCi).HasColumnName("FPL_CF_CI");
            entity.Property(e => e.FplCfFap).HasColumnName("FPL_CF_FAP");
            entity.Property(e => e.FplCfFpi).HasColumnName("FPL_CF_FPI");
            entity.Property(e => e.FplCfPrd).HasColumnName("FPL_CF_PRD");
            entity.Property(e => e.FplDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FPL_Descripcion");
            entity.Property(e => e.FplDescuento).HasColumnName("FPL_Descuento");
            entity.Property(e => e.FplImporte).HasColumnName("FPL_Importe");
            entity.Property(e => e.FplPrecioUd).HasColumnName("FPL_PrecioUd");
            entity.Property(e => e.FplTitulo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FPL_Titulo");
            entity.Property(e => e.FplUnidades).HasColumnName("FPL_Unidades");
            entity.Property(e => e.ImpNpedido)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("imp_npedido");
            entity.Property(e => e.ImpProductocodigo)
                .HasMaxLength(15)
                .HasColumnName("imp_productocodigo");

            entity.HasOne(d => d.FplCfFapNavigation).WithMany(p => p.TFacturasProductosLineas)
                .HasForeignKey(d => d.FplCfFap)
                .HasConstraintName("FK_T_FacturasProductosLineas_T_FacturasProductos");

            entity.HasOne(d => d.FplCfPrdNavigation).WithMany(p => p.TFacturasProductosLineas)
                .HasForeignKey(d => d.FplCfPrd)
                .HasConstraintName("FK_T_FacturasProductosLineas_T_Productos");
        });

        modelBuilder.Entity<TFacturasRecibida>(entity =>
        {
            entity.HasKey(e => e.FarClave).HasFillFactor(80);

            entity.ToTable("T_FacturasRecibidas");

            entity.HasIndex(e => e.FarCfCg, "CG").HasFillFactor(80);

            entity.HasIndex(e => e.FarCfFri, "FRI").HasFillFactor(80);

            entity.HasIndex(e => e.FarCfLla, "LLA").HasFillFactor(80);

            entity.HasIndex(e => e.FarCfPfp, "PFP").HasFillFactor(80);

            entity.HasIndex(e => e.FarCfPrc, "PRC").HasFillFactor(80);

            entity.HasIndex(e => e.FarCfPrd, "PRD").HasFillFactor(80);

            entity.HasIndex(e => e.FarCfPrv, "PRV").HasFillFactor(80);

            entity.HasIndex(e => e.FarFecha, "fecha").HasFillFactor(80);

            entity.HasIndex(e => e.FarNumero, "numero").HasFillFactor(80);

            entity.Property(e => e.FarClave).HasColumnName("FAR_Clave");
            entity.Property(e => e.FarBaseImponible).HasColumnName("FAR_BaseImponible");
            entity.Property(e => e.FarCfCg).HasColumnName("FAR_CF_CG");
            entity.Property(e => e.FarCfFri)
                .HasMaxLength(5)
                .HasColumnName("FAR_CF_FRI");
            entity.Property(e => e.FarCfLla).HasColumnName("FAR_CF_LLA");
            entity.Property(e => e.FarCfPfp).HasColumnName("FAR_CF_PFP");
            entity.Property(e => e.FarCfPrc).HasColumnName("FAR_CF_PRC");
            entity.Property(e => e.FarCfPrd).HasColumnName("FAR_CF_PRD");
            entity.Property(e => e.FarCfPrv).HasColumnName("FAR_CF_PRV");
            entity.Property(e => e.FarConcepto)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("FAR_Concepto");
            entity.Property(e => e.FarEnContabilidad).HasColumnName("FAR_EnContabilidad");
            entity.Property(e => e.FarFecIva)
                .HasColumnType("datetime")
                .HasColumnName("FAR_FecIVA");
            entity.Property(e => e.FarFecRecepcion)
                .HasColumnType("datetime")
                .HasColumnName("FAR_FecRecepcion");
            entity.Property(e => e.FarFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAR_Fecha");
            entity.Property(e => e.FarFechaVencimiento)
                .HasColumnType("smalldatetime")
                .HasColumnName("FAR_FechaVencimiento");
            entity.Property(e => e.FarImporte).HasColumnName("FAR_Importe");
            entity.Property(e => e.FarImputaConta).HasColumnName("FAR_ImputaConta");
            entity.Property(e => e.FarNjustificante)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.FarNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAR_Numero");
            entity.Property(e => e.FarRetencionGarantia)
                .HasDefaultValue(0.0)
                .HasColumnName("FAR_retencionGarantia");
            entity.Property(e => e.FarSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAR_Serie");
            entity.Property(e => e.FarSituacionPago).HasColumnName("FAR_SituacionPago");
            entity.Property(e => e.FarTipoImpuestoId)
                .HasMaxLength(5)
                .HasColumnName("FAR_tipoImpuesto_id");
            entity.Property(e => e.FarVigencia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FAR_Vigencia");
            entity.Property(e => e.ImpCuentagasto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("imp_cuentagasto");
            entity.Property(e => e.ImpLetradepartamento)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_letradepartamento");
            entity.Property(e => e.ImpLlamada)
                .HasMaxLength(50)
                .HasColumnName("imp_llamada");
            entity.Property(e => e.ImpNombreproveedor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("imp_nombreproveedor");
            entity.Property(e => e.ImpNumeromantenimiento).HasColumnName("imp_numeromantenimiento");
            entity.Property(e => e.ImpNumeroservicio).HasColumnName("imp_numeroservicio");

            entity.HasOne(d => d.FarCfPrcNavigation).WithMany(p => p.TFacturasRecibida)
                .HasForeignKey(d => d.FarCfPrc)
                .HasConstraintName("FK_T_FacturasRecibidas_T_ProductosCompra");
        });

        modelBuilder.Entity<TFacturasRecibidasImpuesto>(entity =>
        {
            entity.HasKey(e => e.FriClave).HasFillFactor(80);

            entity.ToTable("T_FacturasRecibidasImpuestos");

            entity.Property(e => e.FriClave).HasColumnName("FRI_Clave");
            entity.Property(e => e.FriCodigo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FRI_Codigo");
            entity.Property(e => e.FriDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FRI_Descripcion");
            entity.Property(e => e.FriValor)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("FRI_Valor");
        });

        modelBuilder.Entity<TFacturasRecibidasLinea>(entity =>
        {
            entity.HasKey(e => e.FrlClave).HasFillFactor(80);

            entity.ToTable("T_FacturasRecibidasLineas");

            entity.HasIndex(e => e.FrlCfCg, "CG").HasFillFactor(80);

            entity.HasIndex(e => e.FrlCfFar, "FAR").HasFillFactor(80);

            entity.HasIndex(e => e.FrlCfFri, "FRI").HasFillFactor(80);

            entity.HasIndex(e => e.FrlCfMan, "MAN").HasFillFactor(80);

            entity.HasIndex(e => e.FrlCfPar, "PAR").HasFillFactor(80);

            entity.HasIndex(e => e.FrlCfSer, "SER").HasFillFactor(80);

            entity.Property(e => e.FrlClave).HasColumnName("FRL_Clave");
            entity.Property(e => e.FrlBaseImponible).HasColumnName("FRL_BaseImponible");
            entity.Property(e => e.FrlCfCg).HasColumnName("FRL_CF_CG");
            entity.Property(e => e.FrlCfDep).HasColumnName("FRL_CF_Dep");
            entity.Property(e => e.FrlCfFar).HasColumnName("FRL_CF_FAR");
            entity.Property(e => e.FrlCfFri)
                .HasMaxLength(5)
                .HasColumnName("FRL_CF_FRI");
            entity.Property(e => e.FrlCfMan)
                .HasDefaultValue(0)
                .HasColumnName("FRL_CF_MAN");
            entity.Property(e => e.FrlCfPar).HasColumnName("FRL_CF_PAR");
            entity.Property(e => e.FrlCfSer)
                .HasDefaultValue(0)
                .HasColumnName("FRL_CF_SER");
            entity.Property(e => e.FrlDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FRL_Descripcion");
            entity.Property(e => e.FrlImporte).HasColumnName("FRL_Importe");
            entity.Property(e => e.FrlPrecioUd).HasColumnName("FRL_PrecioUd");
            entity.Property(e => e.FrlTitulo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FRL_Titulo");
            entity.Property(e => e.FrlUnidades).HasColumnName("FRL_Unidades");
            entity.Property(e => e.ImpLetradepartamento)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_letradepartamento");

            entity.HasOne(d => d.FrlCfFarNavigation).WithMany(p => p.TFacturasRecibidasLineas)
                .HasForeignKey(d => d.FrlCfFar)
                .HasConstraintName("FK_T_FacturasRecibidasLineas_T_FacturasRecibidas");
        });

        modelBuilder.Entity<TFacturasServicio>(entity =>
        {
            entity.HasKey(e => e.FasClave).HasFillFactor(80);

            entity.ToTable("T_FacturasServicios");

            entity.HasIndex(e => e.FasCfCfp, "CFP").HasFillFactor(80);

            entity.HasIndex(e => e.FasCfClc, "CLC").HasFillFactor(80);

            entity.HasIndex(e => new { e.FasClave, e.FasCfSer, e.FasCfMan, e.FasFecha, e.FasFecVtoReal }, "Detodo").HasFillFactor(80);

            entity.HasIndex(e => new { e.FasClave, e.FasFecha }, "FAS_Clave+FAS_Fecha").HasFillFactor(80);

            entity.HasIndex(e => e.FasNumero, "FAS_Numero").HasFillFactor(80);

            entity.HasIndex(e => e.FasCfIva, "IVA").HasFillFactor(80);

            entity.HasIndex(e => e.FasCfMan, "MAN").HasFillFactor(80);

            entity.HasIndex(e => e.FasCfSer, "SER").HasFillFactor(80);

            entity.HasIndex(e => e.FasFecha, "fecha").HasFillFactor(80);

            entity.HasIndex(e => new { e.FasFecha, e.FasCfSer }, "fecha_erv").HasFillFactor(80);

            entity.HasIndex(e => new { e.FasFecha, e.FasCfMan }, "fecha_man").HasFillFactor(80);

            entity.HasIndex(e => e.ImpNumerofacturaletra, "imp_numeroletra").HasFillFactor(80);

            entity.HasIndex(e => e.FasPagada, "pagada").HasFillFactor(80);

            entity.HasIndex(e => e.FasPagadaRetencion, "pagadaRetencion").HasFillFactor(80);

            entity.HasIndex(e => e.FasSerie, "serie").HasFillFactor(80);

            entity.HasIndex(e => e.FasFecVtoReal, "vtoReal").HasFillFactor(80);

            entity.HasIndex(e => e.FasFecVtoRealRetencion, "vtoRealRetencion").HasFillFactor(80);

            entity.Property(e => e.FasClave).HasColumnName("FAS_Clave");
            entity.Property(e => e.FasBilmp).HasColumnName("FAS_BILMP");
            entity.Property(e => e.FasBirst).HasColumnName("FAS_BIRST");
            entity.Property(e => e.FasBitotal).HasColumnName("FAS_BITotal");
            entity.Property(e => e.FasBitotallImpresion).HasColumnName("FAS_BITotallImpresion");
            entity.Property(e => e.FasBiver).HasColumnName("FAS_BIVER");
            entity.Property(e => e.FasCfCfp).HasColumnName("FAS_CF_CFP");
            entity.Property(e => e.FasCfClc).HasColumnName("FAS_CF_CLC");
            entity.Property(e => e.FasCfIva).HasColumnName("FAS_CF_IVA");
            entity.Property(e => e.FasCfMan)
                .HasDefaultValue(0)
                .HasColumnName("FAS_CF_MAN");
            entity.Property(e => e.FasCfSer)
                .HasDefaultValue(0)
                .HasColumnName("FAS_CF_SER");
            entity.Property(e => e.FasCreadoPdf).HasColumnName("FAS_CreadoPDF");
            entity.Property(e => e.FasDiasFentrega).HasColumnName("FAS_DiasFEntrega");
            entity.Property(e => e.FasDiasFvto).HasColumnName("FAS_DiasFVTO");
            entity.Property(e => e.FasEnContabilidad).HasColumnName("FAS_EnContabilidad");
            entity.Property(e => e.FasFecEntregaReal)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecEntregaReal");
            entity.Property(e => e.FasFecEntregaRealRetencion)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecEntregaRealRetencion");
            entity.Property(e => e.FasFecEntregaTeorica)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecEntregaTeorica");
            entity.Property(e => e.FasFecEntregaTeoricaRetencion)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecEntregaTeoricaRetencion");
            entity.Property(e => e.FasFecRetencion)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecRetencion");
            entity.Property(e => e.FasFecVtoReal)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecVtoReal");
            entity.Property(e => e.FasFecVtoRealRetencion)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecVtoRealRetencion");
            entity.Property(e => e.FasFecVtoTeorica)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecVtoTeorica");
            entity.Property(e => e.FasFecVtoTeoricaRetencion)
                .HasColumnType("datetime")
                .HasColumnName("FAS_FecVtoTeoricaRetencion");
            entity.Property(e => e.FasFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAS_Fecha");
            entity.Property(e => e.FasImpresa)
                .HasDefaultValue(false)
                .HasColumnName("FAS_Impresa");
            entity.Property(e => e.FasIrpfimpresion).HasColumnName("FAS_IRPFImpresion");
            entity.Property(e => e.FasIvaimpresion).HasColumnName("FAS_IVAImpresion");
            entity.Property(e => e.FasIvaporImpresion).HasColumnName("FAS_IVAporImpresion");
            entity.Property(e => e.FasNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAS_Numero");
            entity.Property(e => e.FasPagada)
                .HasDefaultValue(false)
                .HasColumnName("FAS_Pagada");
            entity.Property(e => e.FasPagadaRetencion)
                .HasDefaultValue(false)
                .HasColumnName("FAS_PagadaRetencion");
            entity.Property(e => e.FasReferencia)
                .HasMaxLength(120)
                .HasColumnName("FAS_Referencia");
            entity.Property(e => e.FasRetencion).HasColumnName("FAS_Retencion");
            entity.Property(e => e.FasSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAS_Serie");
            entity.Property(e => e.FasTotalFinalImpresion).HasColumnName("FAS_TotalFinalImpresion");
            entity.Property(e => e.FasVimet).HasColumnName("FAS_VIMET");
            entity.Property(e => e.ImImpFormaPago)
                .HasMaxLength(50)
                .HasColumnName("im_impFormaPago");
            entity.Property(e => e.ImpClienteCodigo)
                .HasMaxLength(50)
                .HasColumnName("imp_clienteCodigo");
            entity.Property(e => e.ImpClienteNombre)
                .HasMaxLength(50)
                .HasColumnName("imp_ClienteNombre");
            entity.Property(e => e.ImpContactoNombre)
                .HasMaxLength(150)
                .HasColumnName("imp_contactoNombre");
            entity.Property(e => e.ImpIva).HasColumnName("imp_iva");
            entity.Property(e => e.ImpNumerofacturaletra)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_numerofacturaletra");
            entity.Property(e => e.ImpOtro0)
                .HasMaxLength(50)
                .HasColumnName("imp_otro0");
            entity.Property(e => e.ImpOtro1)
                .HasMaxLength(50)
                .HasColumnName("imp_otro1");
            entity.Property(e => e.Impotron1).HasColumnName("impotron1");

            entity.HasOne(d => d.FasCfIvaNavigation).WithMany(p => p.TFacturasServicios)
                .HasForeignKey(d => d.FasCfIva)
                .HasConstraintName("FK_TC_TIPOS_IVA");

            entity.HasOne(d => d.FasCfManNavigation).WithMany(p => p.TFacturasServicios)
                .HasForeignKey(d => d.FasCfMan)
                .HasConstraintName("FK_T_FacturasServicios_T_Mantenimientos");

            entity.HasOne(d => d.FasCfSerNavigation).WithMany(p => p.TFacturasServicios)
                .HasForeignKey(d => d.FasCfSer)
                .HasConstraintName("FK_T_FacturasServicios_T_Servicios");
        });

        modelBuilder.Entity<TFacturasServiciosApunte>(entity =>
        {
            entity.HasKey(e => e.FasaClave).HasFillFactor(80);

            entity.ToTable("T_FacturasServiciosApuntes");

            entity.HasIndex(e => e.FasaCfFap, "FAP").HasFillFactor(80);

            entity.HasIndex(e => e.FasaCfFas, "FAS").HasFillFactor(80);

            entity.HasIndex(e => e.FasaCodigo, "FASA_Codigo").HasFillFactor(80);

            entity.HasIndex(e => e.FasaFecha, "fecha").HasFillFactor(80);

            entity.HasIndex(e => e.ImpIdAppts, "imp_idAppts").HasFillFactor(80);

            entity.HasIndex(e => e.FasaTipo, "tipo").HasFillFactor(80);

            entity.HasIndex(e => new { e.FasaTipo, e.FasaCfFas }, "tipo-fas").HasFillFactor(80);

            entity.Property(e => e.FasaClave).HasColumnName("FASA_Clave");
            entity.Property(e => e.FasaCfFap).HasColumnName("FASA_CF_FAP");
            entity.Property(e => e.FasaCfFas).HasColumnName("FASA_CF_FAS");
            entity.Property(e => e.FasaCodigo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FASA_Codigo");
            entity.Property(e => e.FasaFecha)
                .HasColumnType("datetime")
                .HasColumnName("FASA_Fecha");
            entity.Property(e => e.FasaImporte).HasColumnName("FASA_Importe");
            entity.Property(e => e.FasaTipo)
                .HasMaxLength(50)
                .HasDefaultValue("NOR")
                .HasColumnName("FASA_Tipo");
            entity.Property(e => e.ImpFecharealentrega)
                .HasColumnType("datetime")
                .HasColumnName("imp_fecharealentrega");
            entity.Property(e => e.ImpFecharealvto)
                .HasColumnType("datetime")
                .HasColumnName("imp_fecharealvto");
            entity.Property(e => e.ImpIdAppts).HasColumnName("imp_idAppts");
            entity.Property(e => e.ImpNfactura)
                .HasMaxLength(15)
                .HasColumnName("imp_nfactura");
            entity.Property(e => e.ImpNfacturaP)
                .HasMaxLength(15)
                .HasColumnName("imp_nfacturaP");
            entity.Property(e => e.ImpOtro1)
                .HasMaxLength(50)
                .HasColumnName("imp_otro1");

            entity.HasOne(d => d.FasaCfFasNavigation).WithMany(p => p.TFacturasServiciosApuntes)
                .HasForeignKey(d => d.FasaCfFas)
                .HasConstraintName("FK_T_FacturasServiciosApuntes_T_FacturasServicios");
        });

        modelBuilder.Entity<TFacturasServiciosComentario>(entity =>
        {
            entity.HasKey(e => e.FascClave).HasFillFactor(80);

            entity.ToTable("T_FacturasServiciosComentarios");

            entity.HasIndex(e => e.FascCfEm, "EM").HasFillFactor(80);

            entity.HasIndex(e => e.FascCfFap, "FAP").HasFillFactor(80);

            entity.HasIndex(e => e.FascCfFas, "FAS").HasFillFactor(80);

            entity.Property(e => e.FascClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("FASC_Clave");
            entity.Property(e => e.FascCfEm).HasColumnName("FASC_CF_EM");
            entity.Property(e => e.FascCfFap).HasColumnName("FASC_CF_FAP");
            entity.Property(e => e.FascCfFas).HasColumnName("FASC_CF_FAS");
            entity.Property(e => e.FascComentario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FASC_Comentario");
            entity.Property(e => e.FascFecha)
                .HasColumnType("datetime")
                .HasColumnName("FASC_Fecha");
            entity.Property(e => e.FascFechaProxima)
                .HasColumnType("datetime")
                .HasColumnName("FASC_FechaProxima");
            entity.Property(e => e.FascFechaUltima)
                .HasColumnType("datetime")
                .HasColumnName("FASC_FechaUltima");
            entity.Property(e => e.ImpEmpleadoclave)
                .HasMaxLength(10)
                .HasColumnName("imp_empleadoclave");
            entity.Property(e => e.ImpEmpleadonombre)
                .HasMaxLength(50)
                .HasColumnName("imp_empleadonombre");

            entity.HasOne(d => d.FascClaveNavigation).WithOne(p => p.TFacturasServiciosComentario)
                .HasForeignKey<TFacturasServiciosComentario>(d => d.FascClave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_FacturasServiciosComentarios_T_FacturasServicios");
        });

        modelBuilder.Entity<TFacturasServiciosHijo>(entity =>
        {
            entity.HasKey(e => e.FshClave).HasFillFactor(80);

            entity.ToTable("T_FacturasServiciosHijos");

            entity.Property(e => e.FshClave).HasColumnName("FSH_Clave");
            entity.Property(e => e.FshCfFas).HasColumnName("FSH_CF_FAS");
            entity.Property(e => e.FshCfSer).HasColumnName("FSH_CF_SER");
            entity.Property(e => e.FshCfSerpadre).HasColumnName("FSH_CF_SERPadre");
            entity.Property(e => e.FshDireccion)
                .HasMaxLength(150)
                .HasColumnName("FSH_Direccion");
            entity.Property(e => e.FshFechaFin)
                .HasColumnType("smalldatetime")
                .HasColumnName("FSH_FechaFin");
            entity.Property(e => e.FshFechaInicio)
                .HasColumnType("smalldatetime")
                .HasColumnName("FSH_FechaInicio");
            entity.Property(e => e.FshImporte)
                .HasDefaultValue(0.0)
                .HasColumnName("FSH_Importe");
            entity.Property(e => e.FshIva)
                .HasDefaultValue(0)
                .HasColumnName("FSH_IVA");
            entity.Property(e => e.FshLocalidad)
                .HasMaxLength(150)
                .HasColumnName("FSH_Localidad");
            entity.Property(e => e.FshMiRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FSH_MiRef");
            entity.Property(e => e.FshNumMeses).HasColumnName("FSH_NumMeses");
        });

        modelBuilder.Entity<TFacturasServiciosImpago>(entity =>
        {
            entity.HasKey(e => e.FasiClave).HasFillFactor(80);

            entity.ToTable("T_FacturasServiciosImpagos");

            entity.HasIndex(e => e.FasiCfFap, "FAP").HasFillFactor(80);

            entity.HasIndex(e => e.FasiCfFas, "FAS").HasFillFactor(80);

            entity.HasIndex(e => e.FasiFechaDesde, "fechadesde").HasFillFactor(80);

            entity.HasIndex(e => e.FasiFechaHasta, "fechahasta").HasFillFactor(80);

            entity.HasIndex(e => e.ImpIdAppts, "imp_idAppts").HasFillFactor(80);

            entity.HasIndex(e => e.FasiTipo, "tipo").HasFillFactor(80);

            entity.HasIndex(e => new { e.FasiTipo, e.FasiCfFas }, "tipo-fas").HasFillFactor(80);

            entity.Property(e => e.FasiClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("FASI_Clave");
            entity.Property(e => e.FasiCfFap).HasColumnName("FASI_CF_FAP");
            entity.Property(e => e.FasiCfFas).HasColumnName("FASI_CF_FAS");
            entity.Property(e => e.FasiCfFsa).HasColumnName("FASI_CF_FSA");
            entity.Property(e => e.FasiFechaDesde)
                .HasColumnType("datetime")
                .HasColumnName("FASI_FechaDesde");
            entity.Property(e => e.FasiFechaHasta)
                .HasColumnType("datetime")
                .HasColumnName("FASI_FechaHasta");
            entity.Property(e => e.FasiTipo)
                .HasMaxLength(50)
                .HasDefaultValue("NOR")
                .HasColumnName("FASI_Tipo");
            entity.Property(e => e.ImpFecharealentrega)
                .HasColumnType("datetime")
                .HasColumnName("imp_fecharealentrega");
            entity.Property(e => e.ImpFecharealvto)
                .HasColumnType("datetime")
                .HasColumnName("imp_fecharealvto");
            entity.Property(e => e.ImpIdAppts).HasColumnName("imp_idAppts");
            entity.Property(e => e.ImpImporte).HasColumnName("imp_importe");
            entity.Property(e => e.ImpNfactura)
                .HasMaxLength(15)
                .HasColumnName("imp_nfactura");
            entity.Property(e => e.ImpNfacturap)
                .HasMaxLength(15)
                .HasColumnName("imp_nfacturap");
            entity.Property(e => e.ImpOtro1)
                .HasMaxLength(50)
                .HasColumnName("imp_otro1");

            entity.HasOne(d => d.FasiClaveNavigation).WithOne(p => p.TFacturasServiciosImpago)
                .HasForeignKey<TFacturasServiciosImpago>(d => d.FasiClave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_FacturasServiciosImpagos_T_FacturasServicios");
        });

        modelBuilder.Entity<TFacturasServiciosLinea>(entity =>
        {
            entity.HasKey(e => e.FslClave).HasFillFactor(80);

            entity.ToTable("T_FacturasServiciosLineas");

            entity.HasIndex(e => e.FslCfFas, "FAS").HasFillFactor(80);

            entity.HasIndex(e => e.FslCfPar, "PAR").HasFillFactor(80);

            entity.HasIndex(e => e.ImpIdDetalleServicio, "imp_idDetalleServicio").HasFillFactor(80);

            entity.HasIndex(e => e.ImpNmantenimiento, "imp_nmantenimiento").HasFillFactor(80);

            entity.Property(e => e.FslClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("FSL_Clave");
            entity.Property(e => e.FslCfFas).HasColumnName("FSL_CF_FAS");
            entity.Property(e => e.FslCfPar).HasColumnName("FSL_CF_PAR");
            entity.Property(e => e.FslCosteLmp).HasColumnName("FSL_CosteLMP");
            entity.Property(e => e.FslCosteLmpacumulado).HasColumnName("FSL_CosteLMPAcumulado");
            entity.Property(e => e.FslCosteLmpdx).HasColumnName("FSL_CosteLMPdx");
            entity.Property(e => e.FslCosteLmpi).HasColumnName("FSL_CosteLMPI");
            entity.Property(e => e.FslCosteMet).HasColumnName("FSL_CosteMET");
            entity.Property(e => e.FslCosteMetacumulado).HasColumnName("FSL_CosteMETAcumulado");
            entity.Property(e => e.FslCosteMetdx).HasColumnName("FSL_CosteMETdx");
            entity.Property(e => e.FslCosteMeti).HasColumnName("FSL_CosteMETI");
            entity.Property(e => e.FslCosteRst).HasColumnName("FSL_CosteRST");
            entity.Property(e => e.FslCosteRstacumulado).HasColumnName("FSL_CosteRSTAcumulado");
            entity.Property(e => e.FslCosteRstdx).HasColumnName("FSL_CosteRSTdx");
            entity.Property(e => e.FslCosteRsti).HasColumnName("FSL_CosteRSTI");
            entity.Property(e => e.FslCosteVer).HasColumnName("FSL_CosteVER");
            entity.Property(e => e.FslCosteVeracumulado).HasColumnName("FSL_CosteVERAcumulado");
            entity.Property(e => e.FslCosteVerdx).HasColumnName("FSL_CosteVERdx");
            entity.Property(e => e.FslCosteVeri).HasColumnName("FSL_CosteVERI");
            entity.Property(e => e.FslImporteTotal).HasColumnName("FSL_ImporteTotal");
            entity.Property(e => e.FslPrecioUnidad).HasColumnName("FSL_PrecioUnidad");
            entity.Property(e => e.FslTotalAcumulado).HasColumnName("FSL_totalAcumulado");
            entity.Property(e => e.FslUnidades).HasColumnName("FSL_Unidades");
            entity.Property(e => e.FslUnidadesAcumulado).HasColumnName("FSL_UnidadesAcumulado");
            entity.Property(e => e.ImpEsB)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_esB");
            entity.Property(e => e.ImpIdDetalleServicio).HasColumnName("imp_idDetalleServicio");
            entity.Property(e => e.ImpNmantenimiento)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("imp_nmantenimiento");
            entity.Property(e => e.ImpNservicio)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("imp_nservicio");

            entity.HasOne(d => d.FslCfParNavigation).WithMany(p => p.TFacturasServiciosLineas)
                .HasForeignKey(d => d.FslCfPar)
                .HasConstraintName("FK_T_FacturasServiciosLineas_T_Partidas");

            entity.HasOne(d => d.FslClaveNavigation).WithOne(p => p.TFacturasServiciosLinea)
                .HasForeignKey<TFacturasServiciosLinea>(d => d.FslClave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_FacturasServiciosLineas_T_FacturasServicios");
        });

        modelBuilder.Entity<TFoto>(entity =>
        {
            entity.HasKey(e => e.FoClave).HasFillFactor(80);

            entity.ToTable("T_Fotos");

            entity.Property(e => e.FoClave).HasColumnName("FO_Clave");
            entity.Property(e => e.FoMaximo).HasColumnName("FO_Maximo");
            entity.Property(e => e.FoMinimo).HasColumnName("FO_Minimo");
            entity.Property(e => e.FoRuta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FO_Ruta");
            entity.Property(e => e.FoTipo).HasColumnName("FO_Tipo");
        });

        modelBuilder.Entity<THistoricoPrestoSql>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Histor__3214EC276BAF7344");

            entity.ToTable("T_HistoricoPrestoSQL");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ags).HasColumnName("AGS");
            entity.Property(e => e.CodigoPartida)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Codigo_Partida");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_hora");
            entity.Property(e => e.IdSubcontrata)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ID_subcontrata");
            entity.Property(e => e.ImpCertProl).HasColumnName("ImpCertPROL");
            entity.Property(e => e.ImpCertSub).HasColumnName("ImpCertSUB");
            entity.Property(e => e.Naturaleza)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NumeroServicio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Numero_Servicio");
            entity.Property(e => e.PrecioUdSubcont).HasColumnName("Precio_Ud_Subcont");
            entity.Property(e => e.Puntos).HasColumnName("puntos");
            entity.Property(e => e.Resumen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.SId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_ID");
            entity.Property(e => e.SM)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_M");
            entity.Property(e => e.Subcontrata)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Subcontrata2)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SubcontrataModif)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Subcontrata_modif");
            entity.Property(e => e.TextoPartida)
                .HasMaxLength(7500)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Texto_Partida");
            entity.Property(e => e.Ud)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UdPresSubcont).HasColumnName("Ud_Pres_Subcont");
            entity.Property(e => e.UdSubcontCert).HasColumnName("Ud_Subcont_Cert");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<THistoricoPrestoSqlOld>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Histor__3214EC270EA22EA8");

            entity.ToTable("T_HistoricoPrestoSQL OLD");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ags).HasColumnName("AGS");
            entity.Property(e => e.CodigoPartida)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Codigo_Partida");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_hora");
            entity.Property(e => e.IdSubcontrata)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ID_subcontrata");
            entity.Property(e => e.ImpCertProl).HasColumnName("ImpCertPROL");
            entity.Property(e => e.ImpCertSub).HasColumnName("ImpCertSUB");
            entity.Property(e => e.NumeroServicio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Numero_Servicio");
            entity.Property(e => e.PrecioUdSubcont).HasColumnName("Precio_Ud_Subcont");
            entity.Property(e => e.Puntos).HasColumnName("puntos");
            entity.Property(e => e.Resumen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.SId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_ID");
            entity.Property(e => e.SM)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_M");
            entity.Property(e => e.Subcontrata)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Subcontrata2)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SubcontrataModif)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Subcontrata_modif");
            entity.Property(e => e.TextoPartida)
                .HasMaxLength(7500)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Texto_Partida");
            entity.Property(e => e.Ud)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UdPresSubcont).HasColumnName("Ud_Pres_Subcont");
            entity.Property(e => e.UdSubcontCert).HasColumnName("Ud_Subcont_Cert");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<THistoricoPrestoSqlOld1103>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Histor__3214EC2731E6824E");

            entity.ToTable("T_HistoricoPrestoSQL old 11_03");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ags).HasColumnName("AGS");
            entity.Property(e => e.CodigoPartida)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Codigo_Partida");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_hora");
            entity.Property(e => e.IdSubcontrata)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ID_subcontrata");
            entity.Property(e => e.ImpCertProl).HasColumnName("ImpCertPROL");
            entity.Property(e => e.ImpCertSub).HasColumnName("ImpCertSUB");
            entity.Property(e => e.NumeroServicio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Numero_Servicio");
            entity.Property(e => e.PrecioUdSubcont).HasColumnName("Precio_Ud_Subcont");
            entity.Property(e => e.Puntos).HasColumnName("puntos");
            entity.Property(e => e.Resumen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.SId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_ID");
            entity.Property(e => e.SM)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_M");
            entity.Property(e => e.Subcontrata)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Subcontrata2)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SubcontrataModif)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Subcontrata_modif");
            entity.Property(e => e.TextoPartida)
                .HasMaxLength(7500)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Texto_Partida");
            entity.Property(e => e.Ud)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UdPresSubcont).HasColumnName("Ud_Pres_Subcont");
            entity.Property(e => e.UdSubcontCert).HasColumnName("Ud_Subcont_Cert");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<THistoricoPrestoSqlmal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Histor__3214EC27C7E28619");

            entity.ToTable("T_HistoricoPrestoSQLmal");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ags).HasColumnName("AGS");
            entity.Property(e => e.CodigoPartida)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Codigo_Partida");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_hora");
            entity.Property(e => e.IdSubcontrata)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ID_subcontrata");
            entity.Property(e => e.ImpCertProl).HasColumnName("ImpCertPROL");
            entity.Property(e => e.ImpCertSub).HasColumnName("ImpCertSUB");
            entity.Property(e => e.NumeroServicio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Numero_Servicio");
            entity.Property(e => e.PrecioUdSubcont).HasColumnName("Precio_Ud_Subcont");
            entity.Property(e => e.Puntos).HasColumnName("puntos");
            entity.Property(e => e.Resumen)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.SId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_ID");
            entity.Property(e => e.SM)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("S_M");
            entity.Property(e => e.Subcontrata)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Subcontrata2)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SubcontrataModif)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Subcontrata_modif");
            entity.Property(e => e.TextoPartida)
                .HasMaxLength(7500)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Texto_Partida");
            entity.Property(e => e.Ud)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UdPresSubcont).HasColumnName("Ud_Pres_Subcont");
            entity.Property(e => e.UdSubcontCert).HasColumnName("Ud_Subcont_Cert");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<TMantenimiento>(entity =>
        {
            entity.HasKey(e => e.ManClave).HasFillFactor(80);

            entity.ToTable("T_Mantenimientos");

            entity.HasIndex(e => e.ManCfCdr, "CDR").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfClc, "CLC").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfEm, "EM").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfEmcomercial, "EMCormecial").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfLla, "LLA").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfMa, "MA").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfMan, "MAN").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfPre, "PRE").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfPro, "PRO").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfPrv, "PRV").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfSer, "SER").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfTfa, "TFA").HasFillFactor(80);

            entity.HasIndex(e => e.ManCfTv, "TV").HasFillFactor(80);

            entity.Property(e => e.ManClave).HasColumnName("MAN_Clave");
            entity.Property(e => e.ImpCogidopor)
                .HasMaxLength(50)
                .HasColumnName("imp_cogidopor");
            entity.Property(e => e.ImpComercialcodigo)
                .HasMaxLength(15)
                .HasColumnName("imp_comercialcodigo");
            entity.Property(e => e.ImpLimpieza)
                .HasMaxLength(10)
                .HasColumnName("imp_limpieza");
            entity.Property(e => e.ImpOrigenllamada)
                .HasMaxLength(50)
                .HasColumnName("imp_origenllamada");
            entity.Property(e => e.ImpOtro1)
                .HasMaxLength(50)
                .HasColumnName("imp_otro1");
            entity.Property(e => e.ImpOtro2)
                .HasMaxLength(50)
                .HasColumnName("imp_otro2");
            entity.Property(e => e.ImpOtron1).HasColumnName("imp_otron1");
            entity.Property(e => e.ImpPintura)
                .HasMaxLength(10)
                .HasColumnName("imp_pintura");
            entity.Property(e => e.ImpPropietariocodigo)
                .HasMaxLength(25)
                .HasColumnName("imp_propietariocodigo");
            entity.Property(e => e.ImpTiempofacturacion)
                .HasMaxLength(50)
                .HasColumnName("imp_tiempofacturacion");
            entity.Property(e => e.ImpTipoconrato)
                .HasMaxLength(50)
                .HasColumnName("imp_tipoconrato");
            entity.Property(e => e.ImpTipovia)
                .HasMaxLength(10)
                .HasColumnName("imp_tipovia");
            entity.Property(e => e.ManBaseComision).HasColumnName("MAN_BaseComision");
            entity.Property(e => e.ManCfCdr).HasColumnName("MAN_CF_CDR");
            entity.Property(e => e.ManCfClc).HasColumnName("MAN_CF_CLC");
            entity.Property(e => e.ManCfCli).HasColumnName("MAN_CF_CLI");
            entity.Property(e => e.ManCfEm).HasColumnName("MAN_CF_EM");
            entity.Property(e => e.ManCfEmcomercial).HasColumnName("MAN_CF_EMComercial");
            entity.Property(e => e.ManCfLla).HasColumnName("MAN_CF_LLA");
            entity.Property(e => e.ManCfMa).HasColumnName("MAN_CF_MA");
            entity.Property(e => e.ManCfMan).HasColumnName("MAN_CF_MAN");
            entity.Property(e => e.ManCfPre).HasColumnName("MAN_CF_PRE");
            entity.Property(e => e.ManCfPro).HasColumnName("MAN_CF_PRO");
            entity.Property(e => e.ManCfPrv).HasColumnName("MAN_CF_PRV");
            entity.Property(e => e.ManCfSer).HasColumnName("MAN_CF_SER");
            entity.Property(e => e.ManCfTfa).HasColumnName("MAN_CF_TFA");
            entity.Property(e => e.ManCfTser).HasColumnName("MAN_CF_TSER");
            entity.Property(e => e.ManCfTv).HasColumnName("MAN_CF_TV");
            entity.Property(e => e.ManCodOrigenLlamada)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MAN_CodOrigenLlamada");
            entity.Property(e => e.ManComision).HasColumnName("MAN_Comision");
            entity.Property(e => e.ManCp)
                .HasMaxLength(5)
                .HasColumnName("MAN_CP");
            entity.Property(e => e.ManCuotaMes)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MAN_CuotaMes");
            entity.Property(e => e.ManDireccionServ)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAN_DireccionServ");
            entity.Property(e => e.ManFechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaAlta");
            entity.Property(e => e.ManFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaFin");
            entity.Property(e => e.ManFechaFinReal)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaFinReal");
            entity.Property(e => e.ManFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaInicio");
            entity.Property(e => e.ManFechaLlamada)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaLlamada");
            entity.Property(e => e.ManFechaPeticion)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaPeticion");
            entity.Property(e => e.ManFechaPrevista)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaPrevista");
            entity.Property(e => e.ManFechaReclamacion)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaReclamacion");
            entity.Property(e => e.ManFechaRot)
                .HasColumnType("datetime")
                .HasColumnName("MAN_FechaROT");
            entity.Property(e => e.ManImporte).HasColumnName("MAN_Importe");
            entity.Property(e => e.ManLocal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAN_Local");
            entity.Property(e => e.ManLocalidadServ)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MAN_LocalidadServ");
            entity.Property(e => e.ManMiRef)
                .HasMaxLength(120)
                .HasColumnName("MAN_MiRef");
            entity.Property(e => e.ManNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MAN_Numero");
            entity.Property(e => e.ManObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("MAN_Observaciones");
            entity.Property(e => e.ManOfiContable)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MAN_OfiContable");
            entity.Property(e => e.ManOrgGestor)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MAN_OrgGestor");
            entity.Property(e => e.ManPedidoPor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MAN_PedidoPor");
            entity.Property(e => e.ManPrecioSinIva).HasColumnName("MAN_PrecioSinIVA");
            entity.Property(e => e.ManTipoContrato).HasColumnName("MAN_TipoContrato");
            entity.Property(e => e.ManTipoMantenimiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MAN_TipoMantenimiento");
            entity.Property(e => e.ManTipoPago).HasColumnName("MAN_TipoPago");
            entity.Property(e => e.ManUniTramitadora)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MAN_UniTramitadora");

            entity.HasOne(d => d.ManCfMaNavigation).WithMany(p => p.TMantenimientos)
                .HasForeignKey(d => d.ManCfMa)
                .HasConstraintName("FK_T_Mantenimientos_TC_TiposMantenimiento");
        });

        modelBuilder.Entity<TMaterialSeguridad>(entity =>
        {
            entity.HasKey(e => e.MaterialSeguridadId).HasFillFactor(80);

            entity.ToTable("T_MaterialSeguridad");

            entity.Property(e => e.MaterialSeguridadId).HasColumnName("MaterialSeguridad_id");
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Tipo).HasMaxLength(50);
        });

        modelBuilder.Entity<TMaterialSeguridadMovimiento>(entity =>
        {
            entity.HasKey(e => e.MaterialSeguridadMovimientoId).HasFillFactor(80);

            entity.ToTable("T_MaterialSeguridadMovimientos");

            entity.Property(e => e.MaterialSeguridadMovimientoId).HasColumnName("MaterialSeguridadMovimiento_id");
            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.FechaEntrega)
                .HasColumnType("smalldatetime")
                .HasColumnName("fechaEntrega");
            entity.Property(e => e.Importe).HasColumnName("importe");
            entity.Property(e => e.MaterialId).HasColumnName("material_id");
            entity.Property(e => e.MotivoEntrega)
                .HasMaxLength(100)
                .HasColumnName("motivoEntrega");
            entity.Property(e => e.Unidades).HasColumnName("unidades");
        });

        modelBuilder.Entity<TMotivosDenegado>(entity =>
        {
            entity.HasKey(e => e.MdClave).HasFillFactor(80);

            entity.ToTable("T_MotivosDenegado");

            entity.Property(e => e.MdClave).HasColumnName("MD_Clave");
            entity.Property(e => e.MdMotivo)
                .HasMaxLength(50)
                .HasColumnName("MD_Motivo");
        });

        modelBuilder.Entity<TMotivosDevolucion>(entity =>
        {
            entity.HasKey(e => e.MoClave).HasFillFactor(80);

            entity.ToTable("T_MotivosDevolucion");

            entity.Property(e => e.MoClave).HasColumnName("MO_Clave");
            entity.Property(e => e.MoCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MO_Codigo");
            entity.Property(e => e.MoDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MO_Descripcion");
        });

        modelBuilder.Entity<TOpcionesAvisoPresupuesto>(entity =>
        {
            entity.HasKey(e => e.OpcionesClave).HasFillFactor(80);

            entity.ToTable("T_OpcionesAvisoPresupuestos");

            entity.Property(e => e.OpcionesClave).HasColumnName("Opciones_Clave");
            entity.Property(e => e.OpcionesComercial).HasColumnName("Opciones_Comercial");
            entity.Property(e => e.OpcionesDepartamento).HasColumnName("Opciones_Departamento");
            entity.Property(e => e.OpcionesEmpleadoAgenda).HasColumnName("Opciones_EmpleadoAgenda");
            entity.Property(e => e.OpcionesProximaLlamada).HasColumnName("Opciones_ProximaLlamada");
            entity.Property(e => e.OpcionesTipoCliente).HasColumnName("Opciones_TipoCliente");
        });

        modelBuilder.Entity<TParametro>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_Parametros");

            entity.Property(e => e.FechaCierreAsientos).HasColumnType("datetime");
            entity.Property(e => e.FechaCierreFacturaRecibida).HasColumnType("datetime");
        });

        modelBuilder.Entity<TParametrosAplicacion>(entity =>
        {
            entity.HasKey(e => e.ParametroId).HasFillFactor(80);

            entity.ToTable("T_ParametrosAplicacion");

            entity.Property(e => e.ParametroId)
                .ValueGeneratedNever()
                .HasColumnName("parametro_id");
            entity.Property(e => e.Dato)
                .HasMaxLength(50)
                .HasColumnName("dato");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<TParteIServiciosFecha>(entity =>
        {
            entity.HasKey(e => e.PisfId).HasFillFactor(80);

            entity.ToTable("T_ParteI_Servicios_Fechas");

            entity.Property(e => e.PisfId).HasColumnName("PISF_ID");
            entity.Property(e => e.PisfCfEmpleado).HasColumnName("PISF_CF_Empleado");
            entity.Property(e => e.PisfCfMantenimiento).HasColumnName("PISF_CF_Mantenimiento");
            entity.Property(e => e.PisfCfParte).HasColumnName("PISF_CF_Parte");
            entity.Property(e => e.PisfCfPis).HasColumnName("PISF_CF_PIS");
            entity.Property(e => e.PisfCfServicio).HasColumnName("PISF_CF_Servicio");
            entity.Property(e => e.PisfFecha)
                .HasColumnType("datetime")
                .HasColumnName("PISF_Fecha");
            entity.Property(e => e.PisfHorasExtra)
                .HasMaxLength(7)
                .HasColumnName("PISF_HorasExtra");
            entity.Property(e => e.PisfHorasNormales)
                .HasMaxLength(7)
                .HasColumnName("PISF_HorasNormales");
        });

        modelBuilder.Entity<TParteIcontrolHora>(entity =>
        {
            entity.HasKey(e => e.PisId).HasFillFactor(80);

            entity.ToTable("T_ParteIControlHoras");

            entity.HasIndex(e => e.PiCfEmpleado, "Empleado").HasFillFactor(80);

            entity.HasIndex(e => e.PisCfParte, "Parte").HasFillFactor(80);

            entity.HasIndex(e => e.Fecha, "fecha").HasFillFactor(80);

            entity.Property(e => e.PisId).HasColumnName("PIS_ID");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.PiCfEmpleado).HasColumnName("PI_CF_Empleado");
            entity.Property(e => e.PisCfParte).HasColumnName("PIS_CF_Parte");
            entity.Property(e => e.TotalHe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TotalHE");
            entity.Property(e => e.TotalHn)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TotalHN");

            entity.HasOne(d => d.PiCfEmpleadoNavigation).WithMany(p => p.TParteIcontrolHoras)
                .HasForeignKey(d => d.PiCfEmpleado)
                .HasConstraintName("FK_T_ParteIControlHoras_T_Empleados");
        });

        modelBuilder.Entity<TPartesIndividuale>(entity =>
        {
            entity.HasKey(e => e.PiId).HasFillFactor(80);

            entity.ToTable("T_PartesIndividuales");

            entity.HasIndex(e => e.PiCfEmpleado, "Empleado").HasFillFactor(80);

            entity.Property(e => e.PiId).HasColumnName("PI_Id");
            entity.Property(e => e.PiCfEmpleado).HasColumnName("PI_CF_Empleado");
            entity.Property(e => e.PiFecha)
                .HasColumnType("datetime")
                .HasColumnName("PI_Fecha");
            entity.Property(e => e.PiFechaDesde)
                .HasColumnType("datetime")
                .HasColumnName("PI_FechaDesde");
            entity.Property(e => e.PiFechaHasta)
                .HasColumnType("datetime")
                .HasColumnName("PI_FechaHasta");
            entity.Property(e => e.PiObservaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("PI_Observaciones");
            entity.Property(e => e.PiTotalHoraExtra).HasColumnName("PI_TotalHoraExtra");
            entity.Property(e => e.PiTotalHoras).HasColumnName("PI_TotalHoras");
            entity.Property(e => e.PiTotalHorasExtras)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PI_TotalHorasExtras");
            entity.Property(e => e.PiTotalHorasNormales)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PI_TotalHorasNormales");
            entity.Property(e => e.PiTotalMinutos).HasColumnName("PI_TotalMinutos");
            entity.Property(e => e.PiTotalMinutosExtras).HasColumnName("PI_TotalMinutosExtras");

            entity.HasOne(d => d.PiCfEmpleadoNavigation).WithMany(p => p.TPartesIndividuales)
                .HasForeignKey(d => d.PiCfEmpleado)
                .HasConstraintName("FK_T_PartesIndividuales_T_Empleados");
        });

        modelBuilder.Entity<TPartesIservicio>(entity =>
        {
            entity.HasKey(e => e.PisId).HasFillFactor(80);

            entity.ToTable("T_PartesIServicio");

            entity.HasIndex(e => e.PisCfMantenimiento, "Mantenimiento").HasFillFactor(80);

            entity.HasIndex(e => e.PisCfParte, "Parte").HasFillFactor(80);

            entity.HasIndex(e => e.PisCfServicio, "Servicio").HasFillFactor(80);

            entity.HasIndex(e => e.Tipo, "tipo").HasFillFactor(80);

            entity.Property(e => e.PisId).HasColumnName("PIS_Id");
            entity.Property(e => e.Cliente)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DireccionObra)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.LocalidadObra)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NumeroObra)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PisCfMantenimiento).HasColumnName("PIS_CF_Mantenimiento");
            entity.Property(e => e.PisCfParte).HasColumnName("PIS_CF_Parte");
            entity.Property(e => e.PisCfServicio).HasColumnName("PIS_CF_Servicio");
            entity.Property(e => e.PisHorasExtras1)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_1");
            entity.Property(e => e.PisHorasExtras2)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_2");
            entity.Property(e => e.PisHorasExtras3)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_3");
            entity.Property(e => e.PisHorasExtras4)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_4");
            entity.Property(e => e.PisHorasExtras5)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_5");
            entity.Property(e => e.PisHorasExtras6)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_6");
            entity.Property(e => e.PisHorasExtras7)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasExtras_7");
            entity.Property(e => e.PisHorasNormales1)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_1");
            entity.Property(e => e.PisHorasNormales2)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_2");
            entity.Property(e => e.PisHorasNormales3)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_3");
            entity.Property(e => e.PisHorasNormales4)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_4");
            entity.Property(e => e.PisHorasNormales5)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_5");
            entity.Property(e => e.PisHorasNormales6)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_6");
            entity.Property(e => e.PisHorasNormales7)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PIS_HorasNormales_7");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TotalHe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TotalHE");
            entity.Property(e => e.TotalHn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TotalHN");

            entity.HasOne(d => d.PisCfMantenimientoNavigation).WithMany(p => p.TPartesIservicios)
                .HasForeignKey(d => d.PisCfMantenimiento)
                .HasConstraintName("FK_T_PartesIServicio_T_Mantenimientos");

            entity.HasOne(d => d.PisCfParteNavigation).WithMany(p => p.TPartesIservicios)
                .HasForeignKey(d => d.PisCfParte)
                .HasConstraintName("FK_T_PartesIServicio_T_PartesIndividuales");

            entity.HasOne(d => d.PisCfServicioNavigation).WithMany(p => p.TPartesIservicios)
                .HasForeignKey(d => d.PisCfServicio)
                .HasConstraintName("FK_T_PartesIServicio_T_Servicios");
        });

        modelBuilder.Entity<TPartesPmempleado>(entity =>
        {
            entity.HasKey(e => e.PpmeId).HasFillFactor(80);

            entity.ToTable("T_PartesPMEmpleado");

            entity.HasIndex(e => e.PpmeCfEmpleado, "Empleado").HasFillFactor(80);

            entity.HasIndex(e => e.PpmeCfPpm, "PPM").HasFillFactor(80);

            entity.Property(e => e.PpmeId).HasColumnName("PPME_Id");
            entity.Property(e => e.PpmeCfEmpleado).HasColumnName("PPME_CF_Empleado");
            entity.Property(e => e.PpmeCfPpm).HasColumnName("PPME_CF_PPM");

            entity.HasOne(d => d.PpmeCfEmpleadoNavigation).WithMany(p => p.TPartesPmempleados)
                .HasForeignKey(d => d.PpmeCfEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPMEmpleado_T_Empleados");
        });

        modelBuilder.Entity<TPartesPmservicio>(entity =>
        {
            entity.HasKey(e => e.PpmsId).HasFillFactor(80);

            entity.ToTable("T_PartesPMServicio");

            entity.HasIndex(e => e.PpmsCfMantenimiento, "Mantenimiento").HasFillFactor(80);

            entity.HasIndex(e => e.PpmsCfPpm, "PPM").HasFillFactor(80);

            entity.HasIndex(e => e.PpmsCfServicio, "Servicio").HasFillFactor(80);

            entity.Property(e => e.PpmsId).HasColumnName("PPMS_Id");
            entity.Property(e => e.Cliente)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DireccionObra)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ImpCodPropietario).HasColumnName("imp_codPropietario");
            entity.Property(e => e.LocalidadObra)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NumeroObra)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PpmsCfMantenimiento).HasColumnName("PPMS_CF_Mantenimiento");
            entity.Property(e => e.PpmsCfPpm).HasColumnName("PPMS_CF_PPM");
            entity.Property(e => e.PpmsCfServicio).HasColumnName("PPMS_CF_Servicio");
            entity.Property(e => e.PpmsHextra)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PPMS_HExtra");
            entity.Property(e => e.PpmsHnormal)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PPMS_HNormal");
            entity.Property(e => e.PpmsTipo).HasColumnName("PPMS_Tipo");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TotalHe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TotalHE");
            entity.Property(e => e.TotalHn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TotalHN");

            entity.HasOne(d => d.PpmsCfMantenimientoNavigation).WithMany(p => p.TPartesPmservicios)
                .HasForeignKey(d => d.PpmsCfMantenimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPMServicio_T_Mantenimientos");

            entity.HasOne(d => d.PpmsCfServicioNavigation).WithMany(p => p.TPartesPmservicios)
                .HasForeignKey(d => d.PpmsCfServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPMServicio_T_Servicios");
        });

        modelBuilder.Entity<TPartesPmservicioProducto>(entity =>
        {
            entity.HasKey(e => e.PpmspId).HasFillFactor(80);

            entity.ToTable("T_PartesPMServicioProducto");

            entity.HasIndex(e => e.PpmspCfMantenimiento, "Mantenimiento").HasFillFactor(80);

            entity.HasIndex(e => e.PpmspCfPpm, "PPM").HasFillFactor(80);

            entity.HasIndex(e => e.PpmsCfPpm, "PPM2").HasFillFactor(80);

            entity.HasIndex(e => e.PpmspCfProducto, "Producto").HasFillFactor(80);

            entity.HasIndex(e => e.PpmspCfServicio, "Servicio").HasFillFactor(80);

            entity.Property(e => e.PpmspId).HasColumnName("PPMSP_Id");
            entity.Property(e => e.ImpCodigoProducto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_codigoProducto");
            entity.Property(e => e.Indice).HasColumnName("indice");
            entity.Property(e => e.PpmsCfPpm).HasColumnName("PPMS_CF_PPM");
            entity.Property(e => e.PpmspCantidad).HasColumnName("PPMSP_Cantidad");
            entity.Property(e => e.PpmspCfMantenimiento).HasColumnName("PPMSP_CF_Mantenimiento");
            entity.Property(e => e.PpmspCfPpm).HasColumnName("PPMSP_CF_PPM");
            entity.Property(e => e.PpmspCfProducto).HasColumnName("PPMSP_CF_Producto");
            entity.Property(e => e.PpmspCfServicio).HasColumnName("PPMSP_CF_Servicio");

            entity.HasOne(d => d.PpmspCfMantenimientoNavigation).WithMany(p => p.TPartesPmservicioProductos)
                .HasForeignKey(d => d.PpmspCfMantenimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPMServicioProducto_T_Mantenimientos");

            entity.HasOne(d => d.PpmspCfProductoNavigation).WithMany(p => p.TPartesPmservicioProductos)
                .HasForeignKey(d => d.PpmspCfProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPMServicioProducto_T_Productos");

            entity.HasOne(d => d.PpmspCfServicioNavigation).WithMany(p => p.TPartesPmservicioProductos)
                .HasForeignKey(d => d.PpmspCfServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPMServicioProducto_T_Servicios");
        });

        modelBuilder.Entity<TPartesPorMatricula>(entity =>
        {
            entity.HasKey(e => e.PpmId).HasFillFactor(80);

            entity.ToTable("T_PartesPorMatricula");

            entity.HasIndex(e => e.PpmCfAlmacenDestino, "AlmacenDestino").HasFillFactor(80);

            entity.HasIndex(e => e.PpmFecha, "fecha").HasFillFactor(80);

            entity.Property(e => e.PpmId).HasColumnName("PPM_Id");
            entity.Property(e => e.ImpMatricula)
                .HasMaxLength(50)
                .HasColumnName("imp_matricula");
            entity.Property(e => e.Impnparte).HasColumnName("impnparte");
            entity.Property(e => e.PpmCfAlmacenDestino).HasColumnName("PPM_CF_AlmacenDestino");
            entity.Property(e => e.PpmFecha)
                .HasColumnType("datetime")
                .HasColumnName("PPM_Fecha");
            entity.Property(e => e.PpmKilometrosEntrada).HasColumnName("PPM_KilometrosEntrada");
            entity.Property(e => e.PpmKilometrosSalida).HasColumnName("PPM_KilometrosSalida");
            entity.Property(e => e.PpmObservaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("PPM_Observaciones");
            entity.Property(e => e.TotalHe)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TotalHE");
            entity.Property(e => e.TotalHn)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TotalHN");
            entity.Property(e => e.TotalParte)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.PpmCfAlmacenDestinoNavigation).WithMany(p => p.TPartesPorMatriculas)
                .HasForeignKey(d => d.PpmCfAlmacenDestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_PartesPorMatricula_T_Almacenes");
        });

        modelBuilder.Entity<TPartida>(entity =>
        {
            entity.HasKey(e => e.ParClave).HasFillFactor(80);

            entity.ToTable("T_Partidas");

            entity.HasIndex(e => e.ParCfAct, "ACT").HasFillFactor(80);

            entity.HasIndex(e => e.ParCfDep, "DEP").HasFillFactor(80);

            entity.HasIndex(e => e.ParCfMan, "MAN").HasFillFactor(80);

            entity.HasIndex(e => e.ParCfPrv, "PRV").HasFillFactor(80);

            entity.HasIndex(e => e.ParCfSer, "SER").HasFillFactor(80);

            entity.HasIndex(e => e.ImpActividad, "impactividad").HasFillFactor(80);

            entity.Property(e => e.ParClave).HasColumnName("PAR_Clave");
            entity.Property(e => e.ImpActividad)
                .HasMaxLength(50)
                .HasColumnName("imp_actividad");
            entity.Property(e => e.ImpDepartamento)
                .HasMaxLength(10)
                .HasColumnName("imp_departamento");
            entity.Property(e => e.ImpNfactura)
                .HasMaxLength(50)
                .HasColumnName("imp_nfactura");
            entity.Property(e => e.ImpTipounidad)
                .HasMaxLength(50)
                .HasColumnName("imp_tipounidad");
            entity.Property(e => e.ParCfAct).HasColumnName("PAR_CF_ACT");
            entity.Property(e => e.ParCfDep).HasColumnName("PAR_CF_DEP");
            entity.Property(e => e.ParCfFas).HasColumnName("PAR_CF_FAS");
            entity.Property(e => e.ParCfMan).HasColumnName("PAR_CF_MAN");
            entity.Property(e => e.ParCfPrv).HasColumnName("PAR_CF_PRV");
            entity.Property(e => e.ParCfSer).HasColumnName("PAR_CF_SER");
            entity.Property(e => e.ParCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAR_Codigo");
            entity.Property(e => e.ParComentarios)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("PAR_Comentarios");
            entity.Property(e => e.ParCosteLmp)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteLMP");
            entity.Property(e => e.ParCosteLmpi)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteLMPI");
            entity.Property(e => e.ParCosteMet)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteMET");
            entity.Property(e => e.ParCosteMeti)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteMETI");
            entity.Property(e => e.ParCosteRst)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteRST");
            entity.Property(e => e.ParCosteRsti)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteRSTI");
            entity.Property(e => e.ParCosteVer)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteVER");
            entity.Property(e => e.ParCosteVeri)
                .HasDefaultValue(0.0)
                .HasColumnName("PAR_CosteVERI");
            entity.Property(e => e.ParFechaPetSub)
                .HasColumnType("datetime")
                .HasColumnName("PAR_FechaPetSub");
            entity.Property(e => e.ParMetros).HasColumnName("PAR_Metros");
            entity.Property(e => e.ParMetrosFacturados).HasColumnName("PAR_MetrosFacturados");
            entity.Property(e => e.ParMetrosPto).HasColumnName("PAR_MetrosPto");
            entity.Property(e => e.ParPrecioSub).HasColumnName("PAR_PrecioSub");
            entity.Property(e => e.ParPrecioUd).HasColumnName("PAR_PrecioUd");
            entity.Property(e => e.ParTipoUnidad).HasColumnName("PAR_TipoUnidad");
            entity.Property(e => e.ParTitulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PAR_Titulo");

            entity.HasOne(d => d.ParCfManNavigation).WithMany(p => p.TPartida)
                .HasForeignKey(d => d.ParCfMan)
                .HasConstraintName("FK_T_Partidas_T_Mantenimientos");

            entity.HasOne(d => d.ParCfSerNavigation).WithMany(p => p.TPartida)
                .HasForeignKey(d => d.ParCfSer)
                .HasConstraintName("FK_T_Partidas_T_Servicios");
        });

        modelBuilder.Entity<TPartidasDepartamento>(entity =>
        {
            entity.HasKey(e => e.PardClave).HasFillFactor(80);

            entity.ToTable("T_PartidasDepartamentos");

            entity.HasIndex(e => e.PardCfDep, "DEP").HasFillFactor(80);

            entity.HasIndex(e => e.PardCfPar, "PAR").HasFillFactor(80);

            entity.Property(e => e.PardClave).HasColumnName("PARD_Clave");
            entity.Property(e => e.PardCfDep).HasColumnName("PARD_CF_DEP");
            entity.Property(e => e.PardCfPar).HasColumnName("PARD_CF_PAR");
            entity.Property(e => e.PardPorcent).HasColumnName("PARD_Porcent");

            entity.HasOne(d => d.PardCfParNavigation).WithMany(p => p.TPartidasDepartamentos)
                .HasForeignKey(d => d.PardCfPar)
                .HasConstraintName("FK_T_PartidasDepartamentos_T_Partidas");
        });

        modelBuilder.Entity<TPerfile>(entity =>
        {
            entity.HasKey(e => e.PerClave).HasFillFactor(80);

            entity.ToTable("T_Perfiles");

            entity.Property(e => e.PerClave).HasColumnName("PER_Clave");
            entity.Property(e => e.PerCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PER_Codigo");
            entity.Property(e => e.PerDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PER_Descripcion");
        });

        modelBuilder.Entity<TPresupuesto>(entity =>
        {
            entity.HasKey(e => e.PreClave).HasFillFactor(80);

            entity.ToTable("T_Presupuestos");

            entity.HasIndex(e => e.PreCfCdr, "CDR").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfEm, "EM").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfEmcomercial, "EMComercial").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfEmtecnico, "EMTecnico").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfLla, "LLA").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfPed, "PED").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfPre, "PRE").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfPrv, "PRV").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfSer, "SER").HasFillFactor(80);

            entity.HasIndex(e => e.PreCfTv, "TV").HasFillFactor(80);

            entity.HasIndex(e => e.ImpCogidopor, "imp_comercial").HasFillFactor(80);

            entity.HasIndex(e => e.ImpNombrecliente, "imp_nombrecliente").HasFillFactor(80);

            entity.HasIndex(e => e.Impnombrecomercial, "imp_nombrecomercial").HasFillFactor(80);

            entity.HasIndex(e => e.ImpCodigoOrigenllamada, "imp_origenllamada").HasFillFactor(80);

            entity.HasIndex(e => e.ImpTipovia, "imp_tipovia").HasFillFactor(80);

            entity.HasIndex(e => e.ImpNcliente, "impncliente").HasFillFactor(80);

            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.CfpClave).HasColumnName("CFP_Clave");
            entity.Property(e => e.ImpCodigoOrigenllamada)
                .HasMaxLength(50)
                .HasColumnName("imp_codigoOrigenllamada");
            entity.Property(e => e.ImpCodigoporCodigoemp)
                .HasMaxLength(10)
                .HasColumnName("imp_codigoporCodigoemp");
            entity.Property(e => e.ImpCogidopor)
                .HasMaxLength(200)
                .HasColumnName("imp_cogidopor");
            entity.Property(e => e.ImpNcliente)
                .HasMaxLength(50)
                .HasColumnName("imp_ncliente");
            entity.Property(e => e.ImpNombrecliente)
                .HasMaxLength(200)
                .HasColumnName("imp_nombrecliente");
            entity.Property(e => e.ImpTipovia)
                .HasMaxLength(10)
                .HasColumnName("imp_tipovia");
            entity.Property(e => e.Impnombrecomercial)
                .HasMaxLength(200)
                .HasColumnName("impnombrecomercial");
            entity.Property(e => e.PreCarta).HasColumnName("PRE_Carta");
            entity.Property(e => e.PreCfCdr).HasColumnName("PRE_CF_CDR");
            entity.Property(e => e.PreCfCli).HasColumnName("PRE_CF_CLI");
            entity.Property(e => e.PreCfDdsId)
                .HasDefaultValue(1)
                .HasColumnName("PRE_CF_DDS_ID");
            entity.Property(e => e.PreCfEm).HasColumnName("PRE_CF_EM");
            entity.Property(e => e.PreCfEmcomercial).HasColumnName("PRE_CF_EMComercial");
            entity.Property(e => e.PreCfEmtecnico).HasColumnName("PRE_CF_EMTecnico");
            entity.Property(e => e.PreCfLla).HasColumnName("PRE_CF_LLA");
            entity.Property(e => e.PreCfPed).HasColumnName("PRE_CF_PED");
            entity.Property(e => e.PreCfPre).HasColumnName("PRE_CF_PRE");
            entity.Property(e => e.PreCfPrv).HasColumnName("PRE_CF_PRV");
            entity.Property(e => e.PreCfSer).HasColumnName("PRE_CF_SER");
            entity.Property(e => e.PreCfTser).HasColumnName("PRE_CF_TSER");
            entity.Property(e => e.PreCfTv).HasColumnName("PRE_CF_TV");
            entity.Property(e => e.PreCuotaMensual).HasColumnName("PRE_CuotaMensual");
            entity.Property(e => e.PreCuotaMensualAceptado).HasColumnName("PRE_CuotaMensualAceptado");
            entity.Property(e => e.PreDenegado).HasColumnName("PRE_Denegado");
            entity.Property(e => e.PreDireccionServ)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRE_DireccionServ");
            entity.Property(e => e.PreDuracion).HasColumnName("PRE_Duracion");
            entity.Property(e => e.PreEmail).HasColumnName("PRE_EMail");
            entity.Property(e => e.PreEstado).HasColumnName("PRE_Estado");
            entity.Property(e => e.PreFax).HasColumnName("PRE_Fax");
            entity.Property(e => e.PreFechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("PRE_FechaAlta");
            entity.Property(e => e.PreFechaAprobacion)
                .HasColumnType("datetime")
                .HasColumnName("PRE_FechaAprobacion");
            entity.Property(e => e.PreFechaFirma)
                .HasColumnType("datetime")
                .HasColumnName("PRE_FechaFirma");
            entity.Property(e => e.PreFechaLlamada)
                .HasColumnType("datetime")
                .HasColumnName("PRE_FechaLlamada");
            entity.Property(e => e.PreIdioma).HasColumnName("PRE_Idioma");
            entity.Property(e => e.PreImporteSub).HasColumnName("PRE_ImporteSub");
            entity.Property(e => e.PreLocal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRE_Local");
            entity.Property(e => e.PreLocalidadServ)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRE_LocalidadServ");
            entity.Property(e => e.PreMantUnitario).HasColumnName("PRE_MantUnitario");
            entity.Property(e => e.PreMantUnitarioAceptado).HasColumnName("PRE_MantUnitarioAceptado");
            entity.Property(e => e.PreMiRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRE_MiRef");
            entity.Property(e => e.PreNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRE_Numero");
            entity.Property(e => e.PreObservaciones)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("PRE_Observaciones");
            entity.Property(e => e.PreObservacionesCli)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("PRE_ObservacionesCli");
            entity.Property(e => e.PrePrecio).HasColumnName("PRE_Precio");
            entity.Property(e => e.PreTitulo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRE_Titulo");
            entity.Property(e => e.PreTotales)
                .HasDefaultValue(true)
                .HasColumnName("PRE_TOTALES");
            entity.Property(e => e.PreVencimiento).HasColumnName("PRE_Vencimiento");

            entity.HasOne(d => d.CfpClaveNavigation).WithMany(p => p.TPresupuestos)
                .HasForeignKey(d => d.CfpClave)
                .HasConstraintName("FK_T_Presupuestos_T_CliFormasPago");

            entity.HasOne(d => d.PreCfEmNavigation).WithMany(p => p.TPresupuestos)
                .HasForeignKey(d => d.PreCfEm)
                .HasConstraintName("FK_T_Presupuestos_T_Empleados");
        });

        modelBuilder.Entity<TPresupuestosCapitulo>(entity =>
        {
            entity.HasKey(e => e.CapClave).HasFillFactor(80);

            entity.ToTable("T_PresupuestosCapitulos");

            entity.HasIndex(e => e.CapCfPre, "PRE").HasFillFactor(80);

            entity.Property(e => e.CapClave).HasColumnName("CAP_Clave");
            entity.Property(e => e.CapCfPre).HasColumnName("CAP_CF_PRE");
            entity.Property(e => e.CapCodigo).HasColumnName("CAP_Codigo");
            entity.Property(e => e.CapCodigoText)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAP_CodigoText");
            entity.Property(e => e.CapComentarios)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("CAP_Comentarios");
            entity.Property(e => e.CapDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CAP_Descripcion");

            entity.HasOne(d => d.CapCfPreNavigation).WithMany(p => p.TPresupuestosCapitulos)
                .HasForeignKey(d => d.CapCfPre)
                .HasConstraintName("FK_T_PresupuestosCapitulos_T_Presupuestos");
        });

        modelBuilder.Entity<TPresupuestosContacto>(entity =>
        {
            entity.HasKey(e => e.PrccClave).HasFillFactor(80);

            entity.ToTable("T_PresupuestosContactos");

            entity.HasIndex(e => e.PrccCfClc, "CLC").HasFillFactor(80);

            entity.HasIndex(e => e.PrccCfPre, "PRE").HasFillFactor(80);

            entity.Property(e => e.PrccClave).HasColumnName("PRCC_Clave");
            entity.Property(e => e.PrccCfClc).HasColumnName("PRCC_CF_CLC");
            entity.Property(e => e.PrccCfPre).HasColumnName("PRCC_CF_PRE");
            entity.Property(e => e.PrccComentarios)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRCC_Comentarios");
            entity.Property(e => e.PrccContacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRCC_Contacto");
            entity.Property(e => e.PrccEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRCC_EMail");
            entity.Property(e => e.PrccFax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRCC_Fax");
            entity.Property(e => e.PrccInicial).HasColumnName("PRCC_Inicial");
            entity.Property(e => e.PrccMovil)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRCC_Movil");
            entity.Property(e => e.PrccTlf1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRCC_Tlf1");
            entity.Property(e => e.PrccTlf2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRCC_Tlf2");

            entity.HasOne(d => d.PrccCfPreNavigation).WithMany(p => p.TPresupuestosContactos)
                .HasForeignKey(d => d.PrccCfPre)
                .HasConstraintName("FK_T_PresupuestosContactos_T_Presupuestos");
        });

        modelBuilder.Entity<TPresupuestosLcomentario>(entity =>
        {
            entity.HasKey(e => e.PrcClave).HasFillFactor(80);

            entity.ToTable("T_PresupuestosLComentarios");

            entity.HasIndex(e => e.PrcCfEm, "EM").HasFillFactor(80);

            entity.HasIndex(e => e.PrcCfPre, "PRE").HasFillFactor(80);

            entity.Property(e => e.PrcClave).HasColumnName("PRC_Clave");
            entity.Property(e => e.PrcCfEm).HasColumnName("PRC_CF_EM");
            entity.Property(e => e.PrcCfPre).HasColumnName("PRC_CF_PRE");
            entity.Property(e => e.PrcComentario)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("PRC_Comentario");
            entity.Property(e => e.PrcFecha)
                .HasColumnType("datetime")
                .HasColumnName("PRC_Fecha");
            entity.Property(e => e.PrcFechaProximaLlamada)
                .HasColumnType("datetime")
                .HasColumnName("PRC_FechaProximaLlamada");

            entity.HasOne(d => d.PrcCfPreNavigation).WithMany(p => p.TPresupuestosLcomentarios)
                .HasForeignKey(d => d.PrcCfPre)
                .HasConstraintName("FK_T_PresupuestosLComentarios_T_Presupuestos");
        });

        modelBuilder.Entity<TPresupuestosLpartida>(entity =>
        {
            entity.HasKey(e => e.ProClave).HasFillFactor(80);

            entity.ToTable("T_PresupuestosLPartidas");

            entity.HasIndex(e => e.ProCfAct, "ACT").HasFillFactor(80);

            entity.HasIndex(e => e.ProCfCap, "CAP").HasFillFactor(80);

            entity.HasIndex(e => e.ProCfDep, "DEP").HasFillFactor(80);

            entity.HasIndex(e => e.ProCfPrv, "PRV").HasFillFactor(80);

            entity.Property(e => e.ProClave).HasColumnName("PRO_Clave");
            entity.Property(e => e.CodNumeroPresupuesto).HasColumnName("codNumeroPresupuesto");
            entity.Property(e => e.Concepto)
                .HasMaxLength(50)
                .HasColumnName("concepto");
            entity.Property(e => e.ProCfAct).HasColumnName("PRO_CF_ACT");
            entity.Property(e => e.ProCfCap).HasColumnName("PRO_CF_CAP");
            entity.Property(e => e.ProCfDep).HasColumnName("PRO_CF_DEP");
            entity.Property(e => e.ProCfPrv).HasColumnName("PRO_CF_PRV");
            entity.Property(e => e.ProCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRO_Codigo");
            entity.Property(e => e.ProComentarios)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("PRO_Comentarios");
            entity.Property(e => e.ProEstado).HasColumnName("PRO_Estado");
            entity.Property(e => e.ProFechaPetSub)
                .HasColumnType("datetime")
                .HasColumnName("PRO_FechaPetSub");
            entity.Property(e => e.ProMetros).HasColumnName("PRO_Metros");
            entity.Property(e => e.ProPrecioSub).HasColumnName("PRO_PrecioSub");
            entity.Property(e => e.ProPrecioUd).HasColumnName("PRO_PrecioUd");
            entity.Property(e => e.ProTipoUnidad).HasColumnName("PRO_TipoUnidad");
            entity.Property(e => e.ProTitulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRO_Titulo");

            entity.HasOne(d => d.ProCfCapNavigation).WithMany(p => p.TPresupuestosLpartida)
                .HasForeignKey(d => d.ProCfCap)
                .HasConstraintName("FK_T_PresupuestosLPartidas_T_PresupuestosCapitulos");
        });

        modelBuilder.Entity<TProducto>(entity =>
        {
            entity.HasKey(e => e.PrdClave).HasFillFactor(80);

            entity.ToTable("T_Productos");

            entity.HasIndex(e => e.PrdCfProveedor, "Proveedor").HasFillFactor(80);

            entity.Property(e => e.PrdClave).HasColumnName("PRD_Clave");
            entity.Property(e => e.PrdCfProveedor).HasColumnName("PRD_CF_Proveedor");
            entity.Property(e => e.PrdCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRD_Codigo");
            entity.Property(e => e.PrdDescripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRD_Descripcion");
            entity.Property(e => e.PrdGama)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("PRD_Gama");
            entity.Property(e => e.PrdNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRD_Nombre");
            entity.Property(e => e.PrdRiesgo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRD_RIESGO");
            entity.Property(e => e.PrdStockMin).HasColumnName("PRD_StockMin");
            entity.Property(e => e.PrdUniBase)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRD_UniBase");
            entity.Property(e => e.PrdUnidad).HasColumnName("PRD_Unidad");
        });

        modelBuilder.Entity<TProductosCompra>(entity =>
        {
            entity.HasKey(e => e.PrcClave).HasFillFactor(80);

            entity.ToTable("T_ProductosCompra");

            entity.HasIndex(e => e.PrcCfPrd, "PRD").HasFillFactor(80);

            entity.Property(e => e.PrcClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("PRC_Clave");
            entity.Property(e => e.PrcCfPrd).HasColumnName("PRC_CF_PRD");
            entity.Property(e => e.PrcFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("PRC_FechaFin");
            entity.Property(e => e.PrcFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("PRC_FechaInicio");
            entity.Property(e => e.PrcPrecio).HasColumnName("PRC_Precio");

            entity.HasOne(d => d.PrcClaveNavigation).WithOne(p => p.TProductosCompra)
                .HasForeignKey<TProductosCompra>(d => d.PrcClave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_ProductosCompra_T_Productos");
        });

        modelBuilder.Entity<TProductosGama>(entity =>
        {
            entity.HasKey(e => e.IdGama).HasFillFactor(80);

            entity.ToTable("T_ProductosGama");

            entity.Property(e => e.Gama)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TProductosVentum>(entity =>
        {
            entity.HasKey(e => e.PrvClave).HasFillFactor(80);

            entity.ToTable("T_ProductosVenta");

            entity.HasIndex(e => e.PrvCfPrd, "PRD").HasFillFactor(80);

            entity.HasIndex(e => new { e.PrvFechaInicio, e.PrvFechaFin }, "fechas").HasFillFactor(80);

            entity.HasIndex(e => new { e.PrvCfPrd, e.PrvFechaInicio, e.PrvFechaFin }, "produco_fechas").HasFillFactor(80);

            entity.Property(e => e.PrvClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("PRV_Clave");
            entity.Property(e => e.PrvCfPrd).HasColumnName("PRV_CF_PRD");
            entity.Property(e => e.PrvFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("PRV_FechaFin");
            entity.Property(e => e.PrvFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("PRV_FechaInicio");
            entity.Property(e => e.PrvPrecio).HasColumnName("PRV_Precio");

            entity.HasOne(d => d.PrvClaveNavigation).WithOne(p => p.TProductosVentum)
                .HasForeignKey<TProductosVentum>(d => d.PrvClave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_ProductosVenta_T_Productos");
        });

        modelBuilder.Entity<TPropietario>(entity =>
        {
            entity.HasKey(e => e.ProClave).HasFillFactor(80);

            entity.ToTable("T_Propietarios");

            entity.Property(e => e.ProClave).HasColumnName("PRO_Clave");
            entity.Property(e => e.ImpCodigoanterior)
                .HasMaxLength(10)
                .HasColumnName("imp_codigoanterior");
            entity.Property(e => e.ImpCodigoanteriorint).HasColumnName("imp_codigoanteriorint");
            entity.Property(e => e.ProApellidos)
                .HasMaxLength(50)
                .HasColumnName("PRO_Apellidos");
            entity.Property(e => e.ProCalle)
                .HasMaxLength(50)
                .HasColumnName("PRO_Calle");
            entity.Property(e => e.ProCfPr).HasColumnName("PRO_CF_PR");
            entity.Property(e => e.ProCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRO_Codigo");
            entity.Property(e => e.ProContacto)
                .HasMaxLength(50)
                .HasColumnName("PRO_Contacto");
            entity.Property(e => e.ProCp)
                .HasMaxLength(5)
                .HasColumnName("PRO_CP");
            entity.Property(e => e.ProFax)
                .HasMaxLength(15)
                .HasColumnName("PRO_FAx");
            entity.Property(e => e.ProLocalidad)
                .HasMaxLength(50)
                .HasColumnName("PRO_Localidad");
            entity.Property(e => e.ProMovil)
                .HasMaxLength(15)
                .HasColumnName("PRO_Movil");
            entity.Property(e => e.ProNombre)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("PRO_Nombre");
            entity.Property(e => e.ProNumero)
                .HasMaxLength(10)
                .HasColumnName("PRO_Numero");
            entity.Property(e => e.ProObservaciones)
                .HasMaxLength(50)
                .HasColumnName("PRO_Observaciones");
            entity.Property(e => e.ProPiso)
                .HasMaxLength(10)
                .HasColumnName("PRO_Piso");
            entity.Property(e => e.ProTelefono)
                .HasMaxLength(15)
                .HasColumnName("PRO_Telefono");
        });

        modelBuilder.Entity<TProveedore>(entity =>
        {
            entity.HasKey(e => e.PrvClave).HasFillFactor(80);

            entity.ToTable("T_Proveedores");

            entity.HasIndex(e => e.PrvCfCg, "CG").HasFillFactor(80);

            entity.HasIndex(e => e.PrvCfPfp, "PFP").HasFillFactor(80);

            entity.HasIndex(e => e.PrvCfTip, "TIP").HasFillFactor(80);

            entity.Property(e => e.PrvClave).HasColumnName("PRV_Clave");
            entity.Property(e => e.CodProveedoresAntiguo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codProveedoresAntiguo");
            entity.Property(e => e.PrvBanco)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRV_Banco");
            entity.Property(e => e.PrvCfCg).HasColumnName("PRV_CF_CG");
            entity.Property(e => e.PrvCfPfp).HasColumnName("PRV_CF_PFP");
            entity.Property(e => e.PrvCfTip).HasColumnName("PRV_CF_TIP");
            entity.Property(e => e.PrvCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRV_Codigo");
            entity.Property(e => e.PrvCuenta)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRV_Cuenta");
            entity.Property(e => e.PrvDc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRV_DC");
            entity.Property(e => e.PrvEmailSolicitudPto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRV_EmailSolicitudPto");
            entity.Property(e => e.PrvEstado).HasColumnName("PRV_Estado");
            entity.Property(e => e.PrvIban)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRV_IBAN");
            entity.Property(e => e.PrvInfArchivada).HasColumnName("PRV_InfArchivada");
            entity.Property(e => e.PrvNifcif)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRV_NIFCIF");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.PrvObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PRV_Observaciones");
            entity.Property(e => e.PrvPais)
                .HasMaxLength(2)
                .HasDefaultValue("ES")
                .HasColumnName("PRV_Pais");
            entity.Property(e => e.PrvProductoServicio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRV_ProductoServicio");
            entity.Property(e => e.PrvRetencionGarantia)
                .HasDefaultValue(0.0)
                .HasColumnName("PRV_retencionGarantia");
            entity.Property(e => e.PrvSubcontratado).HasColumnName("PRV_Subcontratado");
            entity.Property(e => e.PrvSucursal)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRV_Sucursal");
            entity.Property(e => e.PrvTipo2)
                .HasMaxLength(50)
                .HasColumnName("PRV_Tipo2");
            entity.Property(e => e.PrvTipoImpuestoId)
                .HasMaxLength(5)
                .HasColumnName("PRV_tipoImpuesto_id");
            entity.Property(e => e.PrvTipoIva)
                .HasMaxLength(10)
                .HasColumnName("PRV_TipoIVA");
            entity.Property(e => e.PrvVisadoEjecucion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoEjecucion");
            entity.Property(e => e.PrvVisadoImporte)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoImporte");
            entity.Property(e => e.PrvVisadoPrevencion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoPrevencion");
            entity.Property(e => e.PrvWeb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Web");
        });

        modelBuilder.Entity<TProveedoresContacto>(entity =>
        {
            entity.HasKey(e => e.PrcClave).HasFillFactor(80);

            entity.ToTable("T_ProveedoresContactos");

            entity.HasIndex(e => e.PrcCfPrd, "PRD").HasFillFactor(80);

            entity.Property(e => e.PrcClave).HasColumnName("PRC_Clave");
            entity.Property(e => e.PrcApellidos)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRC_Apellidos");
            entity.Property(e => e.PrcCargo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRC_Cargo");
            entity.Property(e => e.PrcCfPrd).HasColumnName("PRC_CF_PRD");
            entity.Property(e => e.PrcEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRC_Email");
            entity.Property(e => e.PrcEnActivo).HasColumnName("PRC_EnActivo");
            entity.Property(e => e.PrcFax)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRC_Fax");
            entity.Property(e => e.PrcMovil)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRC_Movil");
            entity.Property(e => e.PrcNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRC_Nombre");
            entity.Property(e => e.PrcNoquieremailing)
                .HasDefaultValue(false)
                .HasColumnName("PRC_noquieremailing");
            entity.Property(e => e.PrcObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PRC_Observaciones");
            entity.Property(e => e.PrcTelefono)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRC_Telefono");
            entity.Property(e => e.PrcTelefono2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRC_Telefono2");

            entity.HasOne(d => d.PrcCfPrdNavigation).WithMany(p => p.TProveedoresContactos)
                .HasForeignKey(d => d.PrcCfPrd)
                .HasConstraintName("FK_T_ProveedoresContactos_T_ProveedoresDirecciones");
        });

        modelBuilder.Entity<TProveedoresDireccione>(entity =>
        {
            entity.HasKey(e => e.PrdClave).HasFillFactor(80);

            entity.ToTable("T_ProveedoresDirecciones");

            entity.HasIndex(e => e.PrdCfPa, "PA").HasFillFactor(80);

            entity.HasIndex(e => e.PrdCfPr, "PR").HasFillFactor(80);

            entity.HasIndex(e => e.PrdCfPrv, "PRV").HasFillFactor(80);

            entity.HasIndex(e => e.PrdCfTv, "TV").HasFillFactor(80);

            entity.Property(e => e.PrdClave).HasColumnName("PRD_Clave");
            entity.Property(e => e.PrdCfPa).HasColumnName("PRD_CF_PA");
            entity.Property(e => e.PrdCfPr).HasColumnName("PRD_CF_PR");
            entity.Property(e => e.PrdCfPrv).HasColumnName("PRD_CF_PRV");
            entity.Property(e => e.PrdCfTv).HasColumnName("PRD_CF_TV");
            entity.Property(e => e.PrdCp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("PRD_CP");
            entity.Property(e => e.PrdFax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRD_Fax");
            entity.Property(e => e.PrdLocalidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRD_Localidad");
            entity.Property(e => e.PrdMovil)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PRD_Movil");
            entity.Property(e => e.PrdNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRD_Nombre");
            entity.Property(e => e.PrdNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRD_Numero");
            entity.Property(e => e.PrdObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PRD_Observaciones");
            entity.Property(e => e.PrdPiso)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRD_Piso");
            entity.Property(e => e.PrdPrincipal).HasColumnName("PRD_Principal");
            entity.Property(e => e.PrdTelefono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRD_Telefono");

            entity.HasOne(d => d.PrdCfPrvNavigation).WithMany(p => p.TProveedoresDirecciones)
                .HasForeignKey(d => d.PrdCfPrv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_ProveedoresDirecciones_T_Proveedores");
        });

        modelBuilder.Entity<TProveedoresEstado>(entity =>
        {
            entity.HasKey(e => e.PeClave).HasFillFactor(80);

            entity.ToTable("T_ProveedoresEstados");

            entity.Property(e => e.PeClave)
                .ValueGeneratedNever()
                .HasColumnName("PE_Clave");
            entity.Property(e => e.PeDescripcion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PE_Descripcion");
        });

        modelBuilder.Entity<TProveedoresFormasPago>(entity =>
        {
            entity.HasKey(e => e.PfpClave).HasFillFactor(80);

            entity.ToTable("T_ProveedoresFormasPago");

            entity.Property(e => e.PfpClave).HasColumnName("PFP_Clave");
            entity.Property(e => e.PfpCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PFP_Codigo");
            entity.Property(e => e.PfpDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PFP_Descripcion");
            entity.Property(e => e.PfpDiasVencimiento).HasColumnName("PFP_DiasVencimiento");
            entity.Property(e => e.PfpVencimiento)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PFP_Vencimiento");
        });

        modelBuilder.Entity<TSeguridadAcceso>(entity =>
        {
            entity.HasKey(e => e.SgacClave).HasFillFactor(80);

            entity.ToTable("T_Seguridad_Accesos");

            entity.Property(e => e.SgacClave)
                .ValueGeneratedNever()
                .HasColumnName("SGAC_Clave");
            entity.Property(e => e.SgacAcceso)
                .HasMaxLength(50)
                .HasColumnName("SGAC_Acceso");
        });

        modelBuilder.Entity<TSeguridadAplicacion>(entity =>
        {
            entity.HasKey(e => e.SgapClave).HasFillFactor(80);

            entity.ToTable("T_Seguridad_Aplicacion");

            entity.Property(e => e.SgapClave)
                .ValueGeneratedNever()
                .HasColumnName("SGAP_Clave");
            entity.Property(e => e.AccesosPermitidos)
                .HasMaxLength(100)
                .HasColumnName("accesosPermitidos");
            entity.Property(e => e.Grupo)
                .HasMaxLength(50)
                .HasColumnName("grupo");
            entity.Property(e => e.Orden).HasColumnName("orden");
            entity.Property(e => e.SgapObjeto)
                .HasMaxLength(250)
                .HasColumnName("SGAP_objeto");
        });

        modelBuilder.Entity<TSeguridadPerfilesAcceso>(entity =>
        {
            entity.HasKey(e => new { e.PerClave, e.SgapClave, e.SgacClave }).HasFillFactor(80);

            entity.ToTable("T_Seguridad_Perfiles_Accesos");

            entity.Property(e => e.PerClave).HasColumnName("PER_Clave");
            entity.Property(e => e.SgapClave).HasColumnName("SGAP_Clave");
            entity.Property(e => e.SgacClave).HasColumnName("SGAC_Clave");
        });

        modelBuilder.Entity<TSer>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_SER");

            entity.Property(e => e.SerCfTser).HasColumnName("SER_CF_TSER");
            entity.Property(e => e.SerClasevia)
                .HasMaxLength(20)
                .HasColumnName("SER_CLASEVIA");
            entity.Property(e => e.SerCp)
                .HasColumnType("numeric(5, 0)")
                .HasColumnName("SER_CP");
            entity.Property(e => e.SerCvia)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("SER_CVIA");
            entity.Property(e => e.SerNombrevia)
                .HasMaxLength(60)
                .HasColumnName("SER_NOMBREVIA");
            entity.Property(e => e.SerParticulavia)
                .HasMaxLength(20)
                .HasColumnName("SER_PARTICULAVIA");
        });

        modelBuilder.Entity<TSerTiposer>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_SER_TIPOSER");

            entity.Property(e => e.TserClave).HasColumnName("TSER_CLAVE");
            entity.Property(e => e.TserDesc)
                .HasMaxLength(30)
                .HasColumnName("TSER_DESC");
        });

        modelBuilder.Entity<TSeriesFactura>(entity =>
        {
            entity.HasKey(e => e.SefSerieA).HasFillFactor(80);

            entity.ToTable("T_SeriesFacturas");

            entity.Property(e => e.SefSerieA)
                .ValueGeneratedNever()
                .HasColumnName("SEF_SerieA");
            entity.Property(e => e.SefSerieB).HasColumnName("SEF_SerieB");
            entity.Property(e => e.SefSerieN).HasColumnName("SEF_SerieN");
            entity.Property(e => e.SefSerieP).HasColumnName("SEF_SerieP");
            entity.Property(e => e.SefSerieY).HasColumnName("SEF_SerieY");
            entity.Property(e => e.SefSerieZ).HasColumnName("SEF_SerieZ");
        });

        modelBuilder.Entity<TServicio>(entity =>
        {
            entity.HasKey(e => e.SerClave).HasFillFactor(80);

            entity.ToTable("T_Servicios");

            entity.HasIndex(e => e.SerCfCdr, "CDR").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfClc, "CLC").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfCli, "CLI").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfEm, "EM").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfEmcomercial, "EMComercial").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfLla, "LLA").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfPre, "PRE").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfPro, "PRO").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfPrv, "PRV").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfSe, "SE").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfSer, "SER").HasFillFactor(80);

            entity.HasIndex(e => e.SerCfTv, "TV").HasFillFactor(80);

            entity.Property(e => e.SerClave).HasColumnName("SER_Clave");
            entity.Property(e => e.ImpCodigocomercial)
                .HasMaxLength(10)
                .HasColumnName("imp_codigocomercial");
            entity.Property(e => e.ImpCodigopropietario)
                .HasMaxLength(10)
                .HasColumnName("imp_codigopropietario");
            entity.Property(e => e.ImpLimpieza)
                .HasMaxLength(10)
                .HasColumnName("imp_limpieza");
            entity.Property(e => e.ImpOrigenllamada)
                .HasMaxLength(10)
                .HasColumnName("imp_origenllamada");
            entity.Property(e => e.ImpOtro1)
                .HasMaxLength(10)
                .HasColumnName("imp_otro1");
            entity.Property(e => e.ImpOtro2)
                .HasMaxLength(10)
                .HasColumnName("imp_otro2");
            entity.Property(e => e.ImpOtro3Num).HasColumnName("imp_otro3Num");
            entity.Property(e => e.ImpPintura)
                .HasMaxLength(10)
                .HasColumnName("imp_pintura");
            entity.Property(e => e.ImpTiempofacturacion)
                .HasMaxLength(50)
                .HasColumnName("imp_tiempofacturacion");
            entity.Property(e => e.ImpTipocontrato)
                .HasMaxLength(50)
                .HasColumnName("imp_tipocontrato");
            entity.Property(e => e.ImpTipovia)
                .HasMaxLength(10)
                .HasColumnName("imp_tipovia");
            entity.Property(e => e.SerBaseComision).HasColumnName("SER_BaseComision");
            entity.Property(e => e.SerCfCdr).HasColumnName("SER_CF_CDR");
            entity.Property(e => e.SerCfClc).HasColumnName("SER_CF_CLC");
            entity.Property(e => e.SerCfCli).HasColumnName("SER_CF_CLI");
            entity.Property(e => e.SerCfEm).HasColumnName("SER_CF_EM");
            entity.Property(e => e.SerCfEmcomercial).HasColumnName("SER_CF_EMComercial");
            entity.Property(e => e.SerCfLla).HasColumnName("SER_CF_LLA");
            entity.Property(e => e.SerCfPre).HasColumnName("SER_CF_PRE");
            entity.Property(e => e.SerCfPro).HasColumnName("SER_CF_PRO");
            entity.Property(e => e.SerCfPrv).HasColumnName("SER_CF_PRV");
            entity.Property(e => e.SerCfSe).HasColumnName("SER_CF_SE");
            entity.Property(e => e.SerCfSer).HasColumnName("SER_CF_SER");
            entity.Property(e => e.SerCfTser).HasColumnName("SER_CF_TSER");
            entity.Property(e => e.SerCfTv).HasColumnName("SER_CF_TV");
            entity.Property(e => e.SerCodOrigenLlamada)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SER_CodOrigenLlamada");
            entity.Property(e => e.SerComision).HasColumnName("SER_Comision");
            entity.Property(e => e.SerCotratoVigente).HasColumnName("SER_CotratoVigente");
            entity.Property(e => e.SerCp)
                .HasMaxLength(5)
                .HasColumnName("SER_CP");
            entity.Property(e => e.SerCristales)
                .HasDefaultValue(false)
                .HasColumnName("SER_Cristales");
            entity.Property(e => e.SerDireccionServ)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SER_DireccionServ");
            entity.Property(e => e.SerFechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaAlta");
            entity.Property(e => e.SerFechaLlamada)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaLlamada");
            entity.Property(e => e.SerFechaPeticion)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaPeticion");
            entity.Property(e => e.SerFechaPrevista)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaPrevista");
            entity.Property(e => e.SerFechaReclamacion)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaReclamacion");
            entity.Property(e => e.SerFechaRot)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaROT");
            entity.Property(e => e.SerFechaTerminacion)
                .HasColumnType("datetime")
                .HasColumnName("SER_FechaTerminacion");
            entity.Property(e => e.SerImporte).HasColumnName("SER_Importe");
            entity.Property(e => e.SerLimpieza).HasColumnName("SER_Limpieza");
            entity.Property(e => e.SerLocal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SER_Local");
            entity.Property(e => e.SerLocalidadServ)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SER_LocalidadServ");
            entity.Property(e => e.SerManCfTfa).HasColumnName("SER_MAN_CF_TFA");
            entity.Property(e => e.SerManCuotaMes)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SER_MAN_CuotaMes");
            entity.Property(e => e.SerManFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("SER_MAN_FechaFin");
            entity.Property(e => e.SerManFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("SER_MAN_FechaInicio");
            entity.Property(e => e.SerManTipoContrato).HasColumnName("SER_MAN_TipoContrato");
            entity.Property(e => e.SerManTipoPago).HasColumnName("SER_MAN_TipoPago");
            entity.Property(e => e.SerMiRef)
                .HasMaxLength(120)
                .HasColumnName("SER_MiRef");
            entity.Property(e => e.SerNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SER_Numero");
            entity.Property(e => e.SerObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("SER_Observaciones");
            entity.Property(e => e.SerOfiContable)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SER_OfiContable");
            entity.Property(e => e.SerOrgGestor)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SER_OrgGestor");
            entity.Property(e => e.SerPedidoPor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SER_PedidoPor");
            entity.Property(e => e.SerPintura).HasColumnName("SER_Pintura");
            entity.Property(e => e.SerPrecioSinIva).HasColumnName("SER_PrecioSinIVA");
            entity.Property(e => e.SerProteccion).HasColumnName("SER_Proteccion");
            entity.Property(e => e.SerTipoFactura).HasColumnName("SER_TipoFactura");
            entity.Property(e => e.SerUniTramitadora)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SER_UniTramitadora");

            entity.HasOne(d => d.SerCfPreNavigation).WithMany(p => p.TServicios)
                .HasForeignKey(d => d.SerCfPre)
                .HasConstraintName("FK_T_Servicios_T_Presupuestos");

            entity.HasOne(d => d.SerCfSeNavigation).WithMany(p => p.TServicios)
                .HasForeignKey(d => d.SerCfSe)
                .HasConstraintName("FK_T_Servicios_TC_TiposServicio");
        });

        modelBuilder.Entity<TablaPresto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TablaPresto");

            entity.Property(e => e.Codigo).HasColumnType("text");
            entity.Property(e => e.Comentarios).HasColumnType("text");
            entity.Property(e => e.Dep)
                .HasColumnType("text")
                .HasColumnName("DEP");
            entity.Property(e => e.Metros)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.PrecioUd)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.TipoUnidad).HasColumnType("text");
            entity.Property(e => e.Titulo).HasColumnType("text");
        });

        modelBuilder.Entity<TcActividade>(entity =>
        {
            entity.HasKey(e => e.ActClave).HasFillFactor(80);

            entity.ToTable("TC_Actividades");

            entity.HasIndex(e => e.ActCfDep, "DEP").HasFillFactor(80);

            entity.Property(e => e.ActClave).HasColumnName("ACT_Clave");
            entity.Property(e => e.ActCfDep).HasColumnName("ACT_CF_DEP");
            entity.Property(e => e.ActDescripcion)
                .HasMaxLength(8000)
                .IsUnicode(false)
                .HasColumnName("ACT_Descripcion");
            entity.Property(e => e.ActDescripcionCatalan)
                .HasMaxLength(8000)
                .IsUnicode(false)
                .HasColumnName("ACT_DescripcionCatalan");
            entity.Property(e => e.ActEstado)
                .HasDefaultValue(true)
                .HasColumnName("ACT_Estado");
            entity.Property(e => e.ActGrupo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACT_Grupo");
            entity.Property(e => e.ActSubgrupo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACT_Subgrupo");
            entity.Property(e => e.ActTipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACT_Tipo");
            entity.Property(e => e.ImpDescripcioncorta)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("imp_descripcioncorta");
            entity.Property(e => e.TcActividadesGrupoClave)
                .HasDefaultValue(0)
                .HasColumnName("TC_ActividadesGrupo_Clave");
            entity.Property(e => e.TcActividadesSubgrupoClave)
                .HasDefaultValue(0)
                .HasColumnName("TC_ActividadesSubgrupo_Clave");
        });

        modelBuilder.Entity<TcActividadesDepartamento>(entity =>
        {
            entity.HasKey(e => e.AdClave).HasFillFactor(80);

            entity.ToTable("TC_ActividadesDepartamentos");

            entity.HasIndex(e => e.AdCfAct, "ACT").HasFillFactor(80);

            entity.HasIndex(e => e.AdCfDep, "DEP").HasFillFactor(80);

            entity.Property(e => e.AdClave).HasColumnName("AD_Clave");
            entity.Property(e => e.AdCfAct).HasColumnName("AD_CF_ACT");
            entity.Property(e => e.AdCfDep).HasColumnName("AD_CF_DEP");
        });

        modelBuilder.Entity<TcActividadesGrupo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TC_ActividadesGrupos");

            entity.Property(e => e.Grupo)
                .HasMaxLength(250)
                .HasColumnName("grupo");
            entity.Property(e => e.TcActividadesGrupoClave)
                .ValueGeneratedOnAdd()
                .HasColumnName("TC_ActividadesGrupo_Clave");
        });

        modelBuilder.Entity<TcActividadesPrecio>(entity =>
        {
            entity.HasKey(e => e.PrcClave).HasFillFactor(80);

            entity.ToTable("TC_ActividadesPrecios");

            entity.Property(e => e.PrcClave).HasColumnName("PRC_Clave");
            entity.Property(e => e.ActClave).HasColumnName("ACT_Clave");
            entity.Property(e => e.PrcFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("PRC_FechaFin");
            entity.Property(e => e.PrcFechaIni)
                .HasColumnType("datetime")
                .HasColumnName("PRC_FechaIni");
            entity.Property(e => e.PrcPrecio)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PRC_Precio");
        });

        modelBuilder.Entity<TcActividadesSubgrupo>(entity =>
        {
            entity.HasKey(e => e.TcActividadesSubgrupoClave).HasFillFactor(80);

            entity.ToTable("TC_ActividadesSubgrupos");

            entity.Property(e => e.TcActividadesSubgrupoClave).HasColumnName("TC_ActividadesSubgrupo_Clave");
            entity.Property(e => e.Subgrupo)
                .HasMaxLength(250)
                .HasColumnName("subgrupo");
        });

        modelBuilder.Entity<TcBic>(entity =>
        {
            entity.HasKey(e => e.Banco).HasFillFactor(80);

            entity.ToTable("TC_BIC");

            entity.Property(e => e.Banco).HasMaxLength(4);
            entity.Property(e => e.Bic).HasMaxLength(11);
            entity.Property(e => e.Descripcion).HasMaxLength(150);
        });

        modelBuilder.Entity<TcCuentasGasto>(entity =>
        {
            entity.HasKey(e => e.CgClave)
                .HasName("PK_TC_CuentasGastos_1")
                .HasFillFactor(80);

            entity.ToTable("TC_CuentasGastos");

            entity.Property(e => e.CgClave).HasColumnName("CG_Clave");
            entity.Property(e => e.CgDescripcion)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CG_Descripcion");
            entity.Property(e => e.CgNumero)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CG_Numero");
        });

        modelBuilder.Entity<TcCuentasIngreso>(entity =>
        {
            entity.HasKey(e => e.CiClave).HasFillFactor(80);

            entity.ToTable("TC_CuentasIngresos");

            entity.Property(e => e.CiClave).HasColumnName("CI_Clave");
            entity.Property(e => e.CiDescripcion)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CI_Descripcion");
            entity.Property(e => e.CiNumero)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CI_Numero");
        });

        modelBuilder.Entity<TcFacturasRetraso>(entity =>
        {
            entity.HasKey(e => e.FarClave).HasFillFactor(80);

            entity.ToTable("TC_FacturasRetrasos");

            entity.Property(e => e.FarClave).HasColumnName("FAR_Clave");
            entity.Property(e => e.FarDescripcion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAR_Descripcion");
        });

        modelBuilder.Entity<TcFestividade>(entity =>
        {
            entity.HasKey(e => e.FesClave).HasFillFactor(80);

            entity.ToTable("TC_Festividades");

            entity.HasIndex(e => e.FesCfDep, "DEP").HasFillFactor(80);

            entity.Property(e => e.FesClave).HasColumnName("FES_Clave");
            entity.Property(e => e.FesCfDep).HasColumnName("FES_CF_DEP");
            entity.Property(e => e.FesFecha)
                .HasColumnType("datetime")
                .HasColumnName("FES_Fecha");
        });

        modelBuilder.Entity<TcIdioma>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(80);

            entity.ToTable("TC_Idiomas");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Idioma)
                .HasMaxLength(50)
                .HasColumnName("idioma");
        });

        modelBuilder.Entity<TcNumero>(entity =>
        {
            entity.HasKey(e => e.NumClave).HasFillFactor(80);

            entity.ToTable("TC_Numeros");

            entity.Property(e => e.NumClave)
                .ValueGeneratedNever()
                .HasColumnName("NUM_Clave");
        });

        modelBuilder.Entity<TcPaise>(entity =>
        {
            entity.HasKey(e => e.PaClave).HasFillFactor(80);

            entity.ToTable("TC_Paises");

            entity.Property(e => e.PaClave).HasColumnName("PA_Clave");
            entity.Property(e => e.PaNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PA_Nombre");
        });

        modelBuilder.Entity<TcPidefactura>(entity =>
        {
            entity.HasKey(e => e.PidefacturaId).HasFillFactor(80);

            entity.ToTable("TC_Pidefactura");

            entity.Property(e => e.PidefacturaId)
                .ValueGeneratedNever()
                .HasColumnName("pidefactura_id");
            entity.Property(e => e.Pidefactura)
                .HasMaxLength(50)
                .HasColumnName("pidefactura");
        });

        modelBuilder.Entity<TcPidefoto>(entity =>
        {
            entity.HasKey(e => e.PidefotosId).HasFillFactor(80);

            entity.ToTable("TC_Pidefotos");

            entity.Property(e => e.PidefotosId)
                .ValueGeneratedNever()
                .HasColumnName("pidefotos_id");
            entity.Property(e => e.Pidefotos)
                .HasMaxLength(50)
                .HasColumnName("pidefotos");
        });

        modelBuilder.Entity<TcProvincia>(entity =>
        {
            entity.HasKey(e => e.PrClave).HasFillFactor(80);

            entity.ToTable("TC_Provincias");

            entity.HasIndex(e => e.PrCfPa, "PA").HasFillFactor(80);

            entity.Property(e => e.PrClave).HasColumnName("PR_Clave");
            entity.Property(e => e.PrCfPa).HasColumnName("PR_CF_PA");
            entity.Property(e => e.PrCodigoPostal).HasColumnName("PR_CodigoPostal");
            entity.Property(e => e.PrMatricula)
                .HasMaxLength(3)
                .HasColumnName("PR_Matricula");
            entity.Property(e => e.PrNombre)
                .HasMaxLength(30)
                .HasColumnName("PR_Nombre");
        });

        modelBuilder.Entity<TcTexto>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TC_TEXTOS");

            entity.Property(e => e.TextCampo)
                .HasMaxLength(50)
                .HasColumnName("TEXT_CAMPO");
            entity.Property(e => e.TextId).HasColumnName("TEXT_ID");
            entity.Property(e => e.TextTabla)
                .HasMaxLength(50)
                .HasColumnName("TEXT_TABLA");
            entity.Property(e => e.TextTexto)
                .HasMaxLength(2000)
                .HasColumnName("TEXT_TEXTO");
        });

        modelBuilder.Entity<TcTiemposFacturacion>(entity =>
        {
            entity.HasKey(e => e.TfaClave).HasFillFactor(80);

            entity.ToTable("TC_TiemposFacturacion");

            entity.Property(e => e.TfaClave).HasColumnName("TFA_Clave");
            entity.Property(e => e.TfaCodigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TFA_Codigo");
            entity.Property(e => e.TfaDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TFA_Descripcion");
            entity.Property(e => e.TfaNumFacturas).HasColumnName("TFA_NumFacturas");
        });

        modelBuilder.Entity<TcTipoPago>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TC_TipoPagos");

            entity.Property(e => e.TpClave).HasColumnName("TP_Clave");
            entity.Property(e => e.TpCodigo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TP_Codigo");
        });

        modelBuilder.Entity<TcTiposContrato>(entity =>
        {
            entity.HasKey(e => e.TconClave).HasFillFactor(80);

            entity.ToTable("TC_TiposContrato");

            entity.Property(e => e.TconClave).HasColumnName("TCON_Clave");
            entity.Property(e => e.TconCodigo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("TCON_Codigo");
            entity.Property(e => e.TconDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TCON_Descripcion");
        });

        modelBuilder.Entity<TcTiposCuentasGasto>(entity =>
        {
            entity.HasKey(e => e.TcgClave)
                .HasName("PK_Tipos_Cuentas_Gastos")
                .HasFillFactor(80);

            entity.ToTable("TC_TiposCuentasGastos");

            entity.Property(e => e.TcgClave).HasColumnName("TCG_Clave");
            entity.Property(e => e.TcgCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TCG_Codigo");
            entity.Property(e => e.TcgDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TCG_Descripcion");
        });

        modelBuilder.Entity<TcTiposFactura>(entity =>
        {
            entity.HasKey(e => e.TpfClave).HasFillFactor(80);

            entity.ToTable("TC_TiposFacturas");

            entity.Property(e => e.TpfClave).HasColumnName("TPF_Clave");
            entity.Property(e => e.TpfCodigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TPF_Codigo");
            entity.Property(e => e.TpfDescripcion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TPF_Descripcion");
        });

        modelBuilder.Entity<TcTiposImpuesto>(entity =>
        {
            entity.HasKey(e => e.ImpuestoId).HasFillFactor(80);

            entity.ToTable("TC_tiposImpuestos");

            entity.Property(e => e.ImpuestoId)
                .HasMaxLength(5)
                .HasColumnName("impuesto_id");
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.AutoFactura).HasMaxLength(10);
            entity.Property(e => e.ClaseIrpf)
                .HasMaxLength(1)
                .HasColumnName("ClaseIRPF");
            entity.Property(e => e.ClaseIva).HasMaxLength(1);
            entity.Property(e => e.Comentario)
                .HasMaxLength(3000)
                .IsUnicode(false);
            entity.Property(e => e.Cuenta)
                .HasMaxLength(10)
                .HasColumnName("cuenta");
            entity.Property(e => e.CuentaIva).HasMaxLength(10);
            entity.Property(e => e.Descripcion).HasMaxLength(30);
            entity.Property(e => e.EmitidasRecibidas)
                .HasMaxLength(1)
                .HasColumnName("Emitidas_Recibidas");
            entity.Property(e => e.GrupoIrpf)
                .HasMaxLength(1)
                .HasColumnName("GrupoIRPF");
            entity.Property(e => e.GrupoIva).HasMaxLength(1);
            entity.Property(e => e.ImpuestoElectronico)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Irpf)
                .HasDefaultValue(0.0)
                .HasColumnName("irpf");
            entity.Property(e => e.Iva)
                .HasDefaultValue(0.0)
                .HasColumnName("iva");
            entity.Property(e => e.Libro).HasMaxLength(2);
            entity.Property(e => e.SubClase).HasMaxLength(1);
            entity.Property(e => e.SubClaseIrpf)
                .HasMaxLength(1)
                .HasColumnName("SubClaseIRPF");
        });

        modelBuilder.Entity<TcTiposIva>(entity =>
        {
            entity.HasKey(e => e.IvaClave).HasFillFactor(80);

            entity.ToTable("TC_TiposIVA");

            entity.Property(e => e.IvaClave).HasColumnName("IVA_Clave");
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.IdTipoImpuesto)
                .HasMaxLength(5)
                .HasColumnName("idTipoImpuesto");
            entity.Property(e => e.IvaDescripcion)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("IVA_Descripcion");
            entity.Property(e => e.IvaPorcentaje).HasColumnName("IVA_Porcentaje");

            entity.HasOne(d => d.IdTipoImpuestoNavigation).WithMany(p => p.TcTiposIvas)
                .HasForeignKey(d => d.IdTipoImpuesto)
                .HasConstraintName("FK_TC_TIPOS_IMPUESTOS");
        });

        modelBuilder.Entity<TcTiposLlamadum>(entity =>
        {
            entity.HasKey(e => e.LlaClave).HasFillFactor(80);

            entity.ToTable("TC_TiposLlamada");

            entity.Property(e => e.LlaClave).HasColumnName("LLA_Clave");
            entity.Property(e => e.LlaCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LLA_Codigo");
            entity.Property(e => e.LlaDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LLA_Descripcion");
        });

        modelBuilder.Entity<TcTiposMantenimiento>(entity =>
        {
            entity.HasKey(e => e.MaClave).HasFillFactor(80);

            entity.ToTable("TC_TiposMantenimiento");

            entity.Property(e => e.MaClave).HasColumnName("MA_Clave");
            entity.Property(e => e.MaCodigo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MA_Codigo");
            entity.Property(e => e.MaDescripcion)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("MA_Descripcion");
        });

        modelBuilder.Entity<TcTiposProveedor>(entity =>
        {
            entity.HasKey(e => e.TipClave).HasFillFactor(80);

            entity.ToTable("TC_TiposProveedor");

            entity.Property(e => e.TipClave).HasColumnName("TIP_Clave");
            entity.Property(e => e.TipCodigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TIP_Codigo");
            entity.Property(e => e.TipDescripcion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TIP_Descripcion");
        });

        modelBuilder.Entity<TcTiposServicio>(entity =>
        {
            entity.HasKey(e => e.SeClave).HasFillFactor(80);

            entity.ToTable("TC_TiposServicio");

            entity.Property(e => e.SeClave).HasColumnName("SE_Clave");
            entity.Property(e => e.SeCodigo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SE_Codigo");
            entity.Property(e => e.SeDescripcion)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("SE_Descripcion");
        });

        modelBuilder.Entity<TcTiposUnidade>(entity =>
        {
            entity.HasKey(e => e.TipoUnidadId).HasFillFactor(80);

            entity.ToTable("TC_TiposUnidades");

            entity.Property(e => e.TipoUnidadId)
                .ValueGeneratedNever()
                .HasColumnName("tipoUnidad_id");
            entity.Property(e => e.TipoUnidad)
                .HasMaxLength(50)
                .HasColumnName("tipoUnidad");
            entity.Property(e => e.UnitElectronica)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TcTiposVium>(entity =>
        {
            entity.HasKey(e => e.TvClave).HasFillFactor(80);

            entity.ToTable("TC_TiposVia");

            entity.Property(e => e.TvClave).HasColumnName("TV_Clave");
            entity.Property(e => e.TvCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TV_Codigo");
            entity.Property(e => e.TvDescripcion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("TV_Descripcion");
        });

        modelBuilder.Entity<TmpCalendarioInforme>(entity =>
        {
            entity.HasKey(e => e.InfcalendarioId).HasFillFactor(80);

            entity.ToTable("tmpCalendarioInformes");

            entity.HasIndex(e => e.CodigoCliente, "codigoCliente").HasFillFactor(80);

            entity.HasIndex(e => e.Usuario, "usuario").HasFillFactor(80);

            entity.Property(e => e.InfcalendarioId).HasColumnName("INFCalendario_Id");
            entity.Property(e => e.Cliente).HasMaxLength(150);
            entity.Property(e => e.CodFormaPago)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CodigoCliente)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Comercial).HasMaxLength(200);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.FasClave).HasColumnName("FAS_Clave");
            entity.Property(e => e.FechaApunte).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaFactura).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaProximaLlamada).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaUltimaLlamada).HasColumnType("smalldatetime");
            entity.Property(e => e.FechaVtoTeorica).HasColumnType("smalldatetime");
            entity.Property(e => e.Localidad).HasMaxLength(100);
            entity.Property(e => e.NombreContacto).HasMaxLength(100);
            entity.Property(e => e.NumFactura)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NumeroDir).HasMaxLength(15);
            entity.Property(e => e.TfnoContacto).HasMaxLength(50);
            entity.Property(e => e.Tipo).HasMaxLength(50);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<TmpCalendarioInformesAux>(entity =>
        {
            entity.HasKey(e => e.InfcalendarioId).HasFillFactor(80);

            entity.ToTable("tmpCalendarioInformesAux");

            entity.Property(e => e.InfcalendarioId).HasColumnName("INFCalendario_Id");
            entity.Property(e => e.FechaVtoTeoricoRetencion).HasColumnType("smalldatetime");
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<TmpCartaMaterialSeguridad>(entity =>
        {
            entity.HasKey(e => e.IdTmpMaterialSeguridad).HasFillFactor(80);

            entity.ToTable("tmpCartaMaterialSeguridad");

            entity.Property(e => e.IdTmpMaterialSeguridad).HasColumnName("idTmpMaterialSeguridad");
            entity.Property(e => e.ApellidosEmpleado).HasMaxLength(150);
            entity.Property(e => e.CodigoEmpleado).HasMaxLength(50);
            entity.Property(e => e.DescripcionMaterial).HasMaxLength(150);
            entity.Property(e => e.FechaEntrega).HasColumnType("smalldatetime");
            entity.Property(e => e.MotivoEntrega).HasMaxLength(50);
            entity.Property(e => e.NombreEmpleado).HasMaxLength(100);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<TmpCartaOtroMaterial>(entity =>
        {
            entity.HasKey(e => e.IdTmpCartaOtroMaterial).HasFillFactor(80);

            entity.ToTable("tmpCartaOtroMaterial");

            entity.Property(e => e.IdTmpCartaOtroMaterial).HasColumnName("idTmpCartaOtroMaterial");
            entity.Property(e => e.ApellidosEmpleado).HasMaxLength(150);
            entity.Property(e => e.CodigoEmpleado).HasMaxLength(50);
            entity.Property(e => e.DescripcionMaterial).HasMaxLength(150);
            entity.Property(e => e.FechaEntrega).HasColumnType("smalldatetime");
            entity.Property(e => e.MotivoEntrega).HasMaxLength(50);
            entity.Property(e => e.NombreEmpleado).HasMaxLength(100);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<TmpCartaTodosMaterial>(entity =>
        {
            entity.HasKey(e => e.IdTmpTodoMaterial).HasFillFactor(80);

            entity.ToTable("tmpCartaTodosMaterial");

            entity.Property(e => e.IdTmpTodoMaterial).HasColumnName("idTmpTodoMaterial");
            entity.Property(e => e.ApellidosEmpleado).HasMaxLength(150);
            entity.Property(e => e.CodigoEmpleado).HasMaxLength(50);
            entity.Property(e => e.DescripcionMaterial).HasMaxLength(150);
            entity.Property(e => e.FechaEntrega).HasColumnType("smalldatetime");
            entity.Property(e => e.MotivoEntrega).HasMaxLength(50);
            entity.Property(e => e.NombreEmpleado).HasMaxLength(100);
            entity.Property(e => e.Usuario).HasMaxLength(50);
        });

        modelBuilder.Entity<TmpComprasVentasInf>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tmpComprasVentasInf");

            entity.Property(e => e.Codigoproducto)
                .HasMaxLength(10)
                .HasColumnName("codigoproducto");
            entity.Property(e => e.Comprasimporte).HasColumnName("comprasimporte");
            entity.Property(e => e.Compraslitros).HasColumnName("compraslitros");
            entity.Property(e => e.Nombreproducto)
                .HasMaxLength(50)
                .HasColumnName("nombreproducto");
            entity.Property(e => e.Usuario)
                .HasMaxLength(50)
                .HasColumnName("usuario");
            entity.Property(e => e.Ventasimporte).HasColumnName("ventasimporte");
            entity.Property(e => e.Ventaslitros).HasColumnName("ventaslitros");
        });

        modelBuilder.Entity<TmpCoste>(entity =>
        {
            entity.HasKey(e => new { e.TmpCostesId, e.EmpleadoId }).HasFillFactor(80);

            entity.ToTable("tmpCostes");

            entity.Property(e => e.TmpCostesId).HasColumnName("tmpCostes_id");
            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Benef)
                .HasDefaultValue(0.0)
                .HasColumnName("benef");
            entity.Property(e => e.Comis)
                .HasDefaultValue(0.0)
                .HasColumnName("comis");
            entity.Property(e => e.Dpto)
                .HasDefaultValue(0)
                .HasColumnName("dpto");
            entity.Property(e => e.Estado)
                .HasDefaultValue(0)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Fechaa)
                .HasColumnType("smalldatetime")
                .HasColumnName("fechaa");
            entity.Property(e => e.Fechau)
                .HasColumnType("smalldatetime")
                .HasColumnName("fechau");
            entity.Property(e => e.Fechau2)
                .HasColumnType("datetime")
                .HasColumnName("fechau2");
            entity.Property(e => e.Horase)
                .HasDefaultValue(0.0)
                .HasColumnName("horase");
            entity.Property(e => e.Importef)
                .HasDefaultValue(0.0)
                .HasColumnName("importef");
            entity.Property(e => e.Nhoras)
                .HasDefaultValue(0)
                .HasColumnName("nhoras");
            entity.Property(e => e.Nmm)
                .HasDefaultValue(0.0)
                .HasColumnName("nmm");
            entity.Property(e => e.Nsvm)
                .HasDefaultValue(0)
                .HasColumnName("nsvm");
            entity.Property(e => e.Obs)
                .HasMaxLength(500)
                .HasColumnName("obs");
            entity.Property(e => e.Orden)
                .HasDefaultValue(0)
                .HasColumnName("orden");
            entity.Property(e => e.PorCostes)
                .HasDefaultValue(0.0)
                .HasColumnName("porCostes");
            entity.Property(e => e.PorDpto)
                .HasDefaultValue(0.0)
                .HasColumnName("porDpto");
            entity.Property(e => e.PorDptoi)
                .HasDefaultValue(0.0)
                .HasColumnName("porDptoi");
            entity.Property(e => e.PorFact)
                .HasDefaultValue(0.0)
                .HasColumnName("porFact");
            entity.Property(e => e.PorGg)
                .HasDefaultValue(0.0)
                .HasColumnName("porGG");
            entity.Property(e => e.PorGgi)
                .HasDefaultValue(0.0)
                .HasColumnName("porGGi");
            entity.Property(e => e.PorceCostes)
                .HasDefaultValue(0.0)
                .HasColumnName("porceCostes");
            entity.Property(e => e.Porcomis)
                .HasDefaultValue(0.0)
                .HasColumnName("porcomis");
            entity.Property(e => e.Porgastosdpto)
                .HasDefaultValue(0.0)
                .HasColumnName("porgastosdpto");
            entity.Property(e => e.Porgastosg)
                .HasDefaultValue(0.0)
                .HasColumnName("porgastosg");
            entity.Property(e => e.Porsvta)
                .HasDefaultValue(0.0)
                .HasColumnName("porsvta");
            entity.Property(e => e.Prod)
                .HasDefaultValue(0.0)
                .HasColumnName("prod");
            entity.Property(e => e.Submat)
                .HasDefaultValue(0.0)
                .HasColumnName("submat");
            entity.Property(e => e.Tcostes)
                .HasDefaultValue(0.0)
                .HasColumnName("tcostes");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");
            entity.Property(e => e.TipoLinea)
                .HasDefaultValue(0)
                .HasColumnName("tipoLinea");
            entity.Property(e => e.TipoLinea2)
                .HasMaxLength(20)
                .HasColumnName("tipoLinea2");
            entity.Property(e => e.TituloFila)
                .HasMaxLength(150)
                .HasColumnName("tituloFila");
            entity.Property(e => e.UltimaFacturaId)
                .HasDefaultValue(0)
                .HasColumnName("ultimaFacturaId");
        });

        modelBuilder.Entity<TmpCostesDpto>(entity =>
        {
            entity.HasKey(e => new { e.TmpCostesId, e.EmpleadoId }).HasFillFactor(80);

            entity.ToTable("tmpCostes_Dptos");

            entity.HasIndex(e => e.EmpleadoId, "empleado").HasFillFactor(80);

            entity.Property(e => e.TmpCostesId).HasColumnName("tmpCostes_id");
            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Benef).HasColumnName("benef");
            entity.Property(e => e.Comis).HasColumnName("comis");
            entity.Property(e => e.Dpto).HasColumnName("dpto");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Fechaa)
                .HasColumnType("smalldatetime")
                .HasColumnName("fechaa");
            entity.Property(e => e.Fechau)
                .HasColumnType("smalldatetime")
                .HasColumnName("fechau");
            entity.Property(e => e.Horase).HasColumnName("horase");
            entity.Property(e => e.Importef).HasColumnName("importef");
            entity.Property(e => e.Nhoras).HasColumnName("nhoras");
            entity.Property(e => e.Nmm).HasColumnName("nmm");
            entity.Property(e => e.Nsvm).HasColumnName("nsvm");
            entity.Property(e => e.Obs)
                .HasMaxLength(500)
                .HasColumnName("obs");
            entity.Property(e => e.Orden).HasColumnName("orden");
            entity.Property(e => e.PorCostes).HasColumnName("porCostes");
            entity.Property(e => e.PorDpto).HasColumnName("porDpto");
            entity.Property(e => e.PorDptoi).HasColumnName("porDptoi");
            entity.Property(e => e.PorGg).HasColumnName("porGG");
            entity.Property(e => e.PorGgi).HasColumnName("porGGi");
            entity.Property(e => e.Porcomis).HasColumnName("porcomis");
            entity.Property(e => e.Porgastosdpto).HasColumnName("porgastosdpto");
            entity.Property(e => e.Porgastosg).HasColumnName("porgastosg");
            entity.Property(e => e.Porsvta).HasColumnName("porsvta");
            entity.Property(e => e.Prod).HasColumnName("prod");
            entity.Property(e => e.Submat).HasColumnName("submat");
            entity.Property(e => e.Tcostes).HasColumnName("tcostes");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");
            entity.Property(e => e.TipoLinea).HasColumnName("tipoLinea");
            entity.Property(e => e.TipoLinea2)
                .HasMaxLength(20)
                .HasColumnName("tipoLinea2");
            entity.Property(e => e.TituloFila)
                .HasMaxLength(50)
                .HasColumnName("tituloFila");
            entity.Property(e => e.UltimaFacturaId).HasColumnName("ultimaFacturaId");
        });

        modelBuilder.Entity<TmpCostesMostrarhorasEmpleado>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.Num }).HasFillFactor(80);

            entity.ToTable("tmpCostesMostrarhorasEmpleado");

            entity.HasIndex(e => e.Empleado, "empleado").HasFillFactor(80);

            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Num).HasColumnName("num");
            entity.Property(e => e.Claveparte)
                .HasMaxLength(15)
                .HasColumnName("claveparte");
            entity.Property(e => e.Dpto)
                .HasMaxLength(5)
                .HasColumnName("dpto");
            entity.Property(e => e.Empleado)
                .HasMaxLength(50)
                .HasColumnName("empleado");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Pphorae)
                .HasDefaultValue(0.0)
                .HasColumnName("pphorae");
            entity.Property(e => e.Pphoran)
                .HasDefaultValue(0.0)
                .HasColumnName("pphoran");
            entity.Property(e => e.Totalhe)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhe");
            entity.Property(e => e.Totalhn)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhn");
            entity.Property(e => e.TotalhoraseImp)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhorase_imp");
            entity.Property(e => e.TotalhorasnImp)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhorasn_imp");
            entity.Property(e => e.Totalme)
                .HasDefaultValue(0.0)
                .HasColumnName("totalme");
            entity.Property(e => e.Totalmn)
                .HasDefaultValue(0.0)
                .HasColumnName("totalmn");
        });

        modelBuilder.Entity<TmpCostesOrden>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.Svm, e.Tipo }).HasFillFactor(80);

            entity.ToTable("tmpCostesOrden");

            entity.HasIndex(e => e.EmpleadoId, "empleado").HasFillFactor(80);

            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Svm).HasColumnName("svm");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");
            entity.Property(e => e.Orden)
                .HasDefaultValue(0)
                .HasColumnName("orden");
            entity.Property(e => e.OrdenA)
                .HasMaxLength(50)
                .HasColumnName("orden_a");
            entity.Property(e => e.OrdenN)
                .HasDefaultValue(0.0)
                .HasColumnName("orden_n");
        });

        modelBuilder.Entity<TmpCostesmostrarProducto>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.Num }).HasFillFactor(80);

            entity.ToTable("tmpCostesmostrarProductos");

            entity.HasIndex(e => e.EmpleadoId, "empleado").HasFillFactor(80);

            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Num).HasColumnName("num");
            entity.Property(e => e.ClaveParte)
                .HasMaxLength(50)
                .HasColumnName("claveParte");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Importe).HasColumnName("importe");
            entity.Property(e => e.Litros)
                .HasDefaultValue(0.0)
                .HasColumnName("litros");
            entity.Property(e => e.Producto)
                .HasMaxLength(50)
                .HasColumnName("producto");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<TmpHora>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.Num }).HasFillFactor(80);

            entity.ToTable("tmpHoras");

            entity.HasIndex(e => e.EmpleadoId, "empleado").HasFillFactor(80);

            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Num).HasColumnName("num");
            entity.Property(e => e.Claveparte)
                .HasMaxLength(15)
                .HasColumnName("claveparte");
            entity.Property(e => e.Descripcion).HasMaxLength(150);
            entity.Property(e => e.Dpto)
                .HasMaxLength(5)
                .HasColumnName("dpto");
            entity.Property(e => e.Empleado)
                .HasMaxLength(50)
                .HasColumnName("empleado");
            entity.Property(e => e.EmpleadoCodigo).HasColumnName("empleado_codigo");
            entity.Property(e => e.Fecha)
                .HasColumnType("smalldatetime")
                .HasColumnName("fecha");
            entity.Property(e => e.MantenimientoId).HasColumnName("Mantenimiento_Id");
            entity.Property(e => e.Pphorae)
                .HasDefaultValue(0.0)
                .HasColumnName("pphorae");
            entity.Property(e => e.Pphoran)
                .HasDefaultValue(0.0)
                .HasColumnName("pphoran");
            entity.Property(e => e.ServicioId).HasColumnName("Servicio_Id");
            entity.Property(e => e.Totalhe)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhe");
            entity.Property(e => e.Totalhn)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhn");
            entity.Property(e => e.TotalhoraseImp)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhorase_imp");
            entity.Property(e => e.TotalhorasnImp)
                .HasDefaultValue(0.0)
                .HasColumnName("totalhorasn_imp");
            entity.Property(e => e.Totalme)
                .HasDefaultValue(0.0)
                .HasColumnName("totalme");
            entity.Property(e => e.Totalmn)
                .HasDefaultValue(0.0)
                .HasColumnName("totalmn");
        });

        modelBuilder.Entity<TmpPedido>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tmpPedido");

            entity.Property(e => e.CosteLitro).HasColumnName("costeLitro");
            entity.Property(e => e.EmpleadoId).HasColumnName("Empleado_id");
            entity.Property(e => e.Producto)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Proveedor)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TmpPedidoFurgonetum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tmpPedidoFurgoneta");

            entity.Property(e => e.EmpleadoId).HasColumnName("Empleado_Id");
            entity.Property(e => e.Furgoneta).HasMaxLength(100);
        });

        modelBuilder.Entity<TmpServiciosImpCodigoCliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(80);

            entity.ToTable("tmpServiciosImpCodigoCliente");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ImpCodigocliente)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("imp_codigocliente");
            entity.Property(e => e.SerClave).HasColumnName("SER_Clave");
        });

        modelBuilder.Entity<TmpStockProducto>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(80);

            entity.ToTable("tmpStockProductos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CodigoProducto)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codigoProducto");
            entity.Property(e => e.IdAlmacen).HasColumnName("idAlmacen");
            entity.Property(e => e.IdProducto).HasColumnName("idProducto");
            entity.Property(e => e.NombreAlmacen)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreAlmacen");
            entity.Property(e => e.NombreProducto)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("nombreProducto");
            entity.Property(e => e.Usuario)
                .HasMaxLength(50)
                .HasColumnName("usuario");
        });

        modelBuilder.Entity<TmpinformespublicidadPto>(entity =>
        {
            entity.HasKey(e => new { e.Mes, e.Ann, e.EmpleadoId }).HasFillFactor(80);

            entity.ToTable("tmpinformespublicidad_pto");

            entity.Property(e => e.Mes)
                .HasMaxLength(25)
                .HasColumnName("mes");
            entity.Property(e => e.Ann).HasColumnName("ann");
            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Mesn).HasColumnName("mesn");
            entity.Property(e => e.Ptoaprobados)
                .HasDefaultValue(0)
                .HasColumnName("ptoaprobados");
            entity.Property(e => e.Ptorealizados)
                .HasDefaultValue(0)
                .HasColumnName("ptorealizados");
        });

        modelBuilder.Entity<TmpinformespublicidadRatio>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.OrigenllamadaId }).HasFillFactor(80);

            entity.ToTable("tmpinformespublicidad_ratio");

            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.OrigenllamadaId).HasColumnName("origenllamada_id");
            entity.Property(e => e.CosteAa)
                .HasDefaultValue(0.0)
                .HasColumnName("costeAA");
            entity.Property(e => e.Costeu)
                .HasDefaultValue(0.0)
                .HasColumnName("costeu");
            entity.Property(e => e.FacturacionMedia)
                .HasDefaultValue(0.0)
                .HasColumnName("facturacionMedia");
            entity.Property(e => e.Numero)
                .HasDefaultValue(0)
                .HasColumnName("numero");
            entity.Property(e => e.Porcena)
                .HasDefaultValue(0.0)
                .HasColumnName("porcena");
            entity.Property(e => e.PublicidadP).HasColumnName("publicidadP");
        });

        modelBuilder.Entity<UltFra>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("UltFra");

            entity.Property(e => e.Codapp)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("CODAPP");
            entity.Property(e => e.FasCfMan).HasColumnName("FAS_CF_MAN");
            entity.Property(e => e.FasCfSer).HasColumnName("FAS_CF_SER");
            entity.Property(e => e.UltFra1)
                .HasColumnType("datetime")
                .HasColumnName("UltFra");
        });

        modelBuilder.Entity<UnionSmMargen>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("UnionSM_Margen");

            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UnionSmMargen2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("UnionSM_Margen_2");

            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VFacturasServicio>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vFacturasServicio");

            entity.Property(e => e.CliClave).HasColumnName("CLI_Clave");
            entity.Property(e => e.CliCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CLI_Codigo");
            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.FasCfMan).HasColumnName("FAS_CF_MAN");
            entity.Property(e => e.FasCfSer).HasColumnName("FAS_CF_SER");
            entity.Property(e => e.FasClave).HasColumnName("FAS_Clave");
            entity.Property(e => e.FasNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAS_Numero");
            entity.Property(e => e.FasSerie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FAS_Serie");
        });

        modelBuilder.Entity<View1PruebaAjuste>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_1 PRUEBA AJUSTES");

            entity.Property(e => e.Cliente)
                .HasMaxLength(316)
                .IsUnicode(false);
            entity.Property(e => e.CosteHoras).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.Numero)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
        });

        modelBuilder.Entity<ViewControlSerMan>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_controlSerMan");

            entity.Property(e => e.Calle)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Propietario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Proveedor)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Tipo)
                .HasMaxLength(13)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosFactEmNormal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Fact_Em_Normal");

            entity.Property(e => e.Lmp).HasColumnName("LMP");
            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<VisadosFactEmOrigen>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Fact_Em_Origen");

            entity.Property(e => e.Lmp).HasColumnName("LMP");
            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UltFra).HasColumnType("datetime");
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<VisadosFactEmitida>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Fact_Emitidas");

            entity.Property(e => e.Lmp).HasColumnName("LMP");
            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.Rst).HasColumnName("RST");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UltFra)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Ver).HasColumnName("VER");
        });

        modelBuilder.Entity<VisadosFactRec>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_fact_rec");

            entity.Property(e => e.CtaProv)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FarBaseImponible).HasColumnName("FAR_BaseImponible");
            entity.Property(e => e.FarFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAR_Fecha");
            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.FarNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAR_Numero");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.PrvVisadoEjecucion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoEjecucion");
            entity.Property(e => e.PrvVisadoImporte)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoImporte");
            entity.Property(e => e.PrvVisadoPrevencion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoPrevencion");
            entity.Property(e => e.Vencimiento).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<VisadosFactRec2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_fact_rec_2");

            entity.Property(e => e.CtaProv)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FarBaseImponible).HasColumnName("FAR_BaseImponible");
            entity.Property(e => e.FarFecha)
                .HasColumnType("datetime")
                .HasColumnName("FAR_Fecha");
            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.FarNumero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("FAR_Numero");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.PrvVisadoEjecucion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoEjecucion");
            entity.Property(e => e.PrvVisadoImporte)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoImporte");
            entity.Property(e => e.PrvVisadoPrevencion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PRV_VisadoPrevencion");
            entity.Property(e => e.Vencimiento).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<VisadosFactRecibida>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Fact_Recibidas");

            entity.Property(e => e.Dpto)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DPTO");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosImporte>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_importes");

            entity.Property(e => e.Cuenta).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Direccion)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Dpto)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DPTO");
            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.FrlBaseImponible).HasColumnName("FRL_BaseImponible");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosImportes2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_importes_2");

            entity.Property(e => e.Cuenta).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Direccion)
                .HasMaxLength(163)
                .IsUnicode(false);
            entity.Property(e => e.Dpto)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DPTO");
            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.FrlBaseImponible).HasColumnName("FRL_BaseImponible");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosJustificante>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_justificantes");

            entity.Property(e => e.Cuenta).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Direccion)
                .HasMaxLength(469)
                .IsUnicode(false);
            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosJustificantes2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_justificantes_2");

            entity.Property(e => e.Cuenta).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Direccion)
                .HasMaxLength(469)
                .IsUnicode(false);
            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosMargeFacem>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VISADOS_MARGE_FACEM");

            entity.Property(e => e.FactPto).HasColumnName("Fact_Pto");
            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosMargeFacem2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Marge_Facem_2");

            entity.Property(e => e.FactPto).HasColumnName("Fact_Pto");
            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosMargenFacrec>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VISADOS_MARGEN_FACREC");

            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Totalrec).HasColumnName("TOTALREC");
        });

        modelBuilder.Entity<VisadosMargenFacrec2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Margen_Facrec_2");

            entity.Property(e => e.NSerMan).HasColumnName("N_Ser_Man");
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Totalrec).HasColumnName("TOTALREC");
        });

        modelBuilder.Entity<VisadosSoloJust>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_solo_JUST");

            entity.Property(e => e.FarNjustificante)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("FAR_NJustificante");
        });

        modelBuilder.Entity<VisadosTotalRecSm>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Total_Rec_SM");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Sm).HasColumnName("SM");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VisadosTotalRecSmBk>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Visados_Total_Rec_SM BK");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PrvNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRV_Nombre");
            entity.Property(e => e.Sm).HasColumnName("SM");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VistaUnionServMan>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vista union serv man");

            entity.Property(e => e.Cliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Departamento)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Localidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Provincia).HasMaxLength(30);
            entity.Property(e => e.Tipo)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.TipoMantenimiento)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VstOpcionesAvisoPresupuesto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vstOpcionesAvisoPresupuesto");

            entity.Property(e => e.CltDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("clt_descripcion");
            entity.Property(e => e.Comercial)
                .HasMaxLength(701)
                .IsUnicode(false);
            entity.Property(e => e.DepCodigo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("dep_codigo");
            entity.Property(e => e.EmpleadoAgenda)
                .HasMaxLength(701)
                .IsUnicode(false);
            entity.Property(e => e.OpcionesClave).HasColumnName("Opciones_Clave");
            entity.Property(e => e.OpcionesComercial).HasColumnName("Opciones_Comercial");
            entity.Property(e => e.OpcionesDepartamento).HasColumnName("Opciones_Departamento");
            entity.Property(e => e.OpcionesEmpleadoAgenda).HasColumnName("Opciones_EmpleadoAgenda");
            entity.Property(e => e.OpcionesProximaLlamada).HasColumnName("Opciones_ProximaLlamada");
            entity.Property(e => e.OpcionesTipoCliente).HasColumnName("Opciones_TipoCliente");
        });

        modelBuilder.Entity<VwEmpleadosDptoTotalesHora>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwEmpleadosDptoTotalesHoras");

            entity.Property(e => e.AgsHoras).HasColumnName("AGS_HORAS");
            entity.Property(e => e.AgsMin).HasColumnName("AGS_MIN");
            entity.Property(e => e.Empleado)
                .HasMaxLength(50)
                .HasColumnName("EMPLEADO");
            entity.Property(e => e.EmpleadoId).HasColumnName("EMPLEADO_ID");
            entity.Property(e => e.RstHoras).HasColumnName("RST_HORAS");
            entity.Property(e => e.RstMin).HasColumnName("RST_MIN");
            entity.Property(e => e.VenHoras).HasColumnName("VEN_HORAS");
            entity.Property(e => e.VenMin).HasColumnName("VEN_MIN");
            entity.Property(e => e.VerHoras).HasColumnName("VER_HORAS");
            entity.Property(e => e.VerMin).HasColumnName("VER_MIN");
        });

        modelBuilder.Entity<VwEmpleadosDptoTotalesHora1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwEmpleados-DptoTotalesHoras");

            entity.Property(e => e.AgsHoras).HasColumnName("AGS_HORAS");
            entity.Property(e => e.AgsMin).HasColumnName("AGS_MIN");
            entity.Property(e => e.Empleado)
                .HasMaxLength(50)
                .HasColumnName("EMPLEADO");
            entity.Property(e => e.EmpleadoId).HasColumnName("EMPLEADO_ID");
            entity.Property(e => e.RstHoras).HasColumnName("RST_HORAS");
            entity.Property(e => e.RstMin).HasColumnName("RST_MIN");
            entity.Property(e => e.VenHoras).HasColumnName("VEN_HORAS");
            entity.Property(e => e.VenMin).HasColumnName("VEN_MIN");
            entity.Property(e => e.VerHoras).HasColumnName("VER_HORAS");
            entity.Property(e => e.VerMin).HasColumnName("VER_MIN");
        });

        modelBuilder.Entity<VwFacturasNoContabilizada>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwFacturasNoContabilizadas");
        });

        modelBuilder.Entity<VwPresupuestoClienteReal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwPresupuestoClienteReal");

            entity.Property(e => e.CdrCp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CDR_CP");
            entity.Property(e => e.CdrLocalidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CDR_Localidad");
            entity.Property(e => e.CdrNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CDR_Nombre");
            entity.Property(e => e.CdrNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CDR_Numero");
            entity.Property(e => e.ClcApellidos)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CLC_Apellidos");
            entity.Property(e => e.ClcNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CLC_Nombre");
            entity.Property(e => e.CliNombreFiscal)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CLI_NombreFiscal");
            entity.Property(e => e.EmApellidos)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("EM_Apellidos");
            entity.Property(e => e.EmNombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EM_Nombre");
            entity.Property(e => e.Ffirma)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FFirma");
            entity.Property(e => e.PrccInicial).HasColumnName("PRCC_Inicial");
            entity.Property(e => e.PreClave).HasColumnName("PRE_Clave");
            entity.Property(e => e.PreDireccionServ)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRE_DireccionServ");
            entity.Property(e => e.PreLocal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRE_Local");
            entity.Property(e => e.PreLocalidadServ)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRE_LocalidadServ");
            entity.Property(e => e.PreNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRE_Numero");
            entity.Property(e => e.TvCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TV_Codigo");
            entity.Property(e => e.TvPpto)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TV_Ppto");
        });

        modelBuilder.Entity<VwPresupuestoPartidasSoloUnDpto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwPresupuestoPartidasSoloUnDpto");

            entity.Property(e => e.CapCfPre).HasColumnName("CAP_CF_PRE");
        });

        modelBuilder.Entity<VwSeguimientoFactura>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwSeguimientoFactura");

            entity.Property(e => e.CodCliente)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EmailReclamacion)
                .HasMaxLength(50)
                .HasColumnName("emailReclamacion");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaEntregaReal).HasColumnType("datetime");
            entity.Property(e => e.FechaEntregaTeorica).HasColumnType("datetime");
            entity.Property(e => e.FechaVencimiento).HasColumnType("datetime");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NumCompleto)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumFactura)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Serie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Timporte).HasColumnName("TImporte");
        });

        modelBuilder.Entity<VwSeguimientoFacturaOld>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwSeguimientoFacturaOLD");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaEntregaReal).HasColumnType("datetime");
            entity.Property(e => e.NumCompleto)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumFactura)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Serie)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Timporte).HasColumnName("TImporte");
        });

        modelBuilder.Entity<VwVistaPptoXpartidasDpto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwVistaPptoXPartidasDpto");

            entity.Property(e => e.CapCfPre).HasColumnName("CAP_CF_PRE");
            entity.Property(e => e.ProCfDep).HasColumnName("PRO_CF_DEP");
        });

        modelBuilder.Entity<VwtmpCostesPercentCostesDpto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwtmpCostesPercentCostesDpto");

            entity.Property(e => e.Dpto).HasColumnName("dpto");
            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Nsvm).HasColumnName("nsvm");
            entity.Property(e => e.Porcecost).HasColumnName("PORCECOST");
            entity.Property(e => e.Porcefact).HasColumnName("PORCEFACT");
            entity.Property(e => e.Tcostes).HasColumnName("tcostes");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");
            entity.Property(e => e.TipoLinea).HasColumnName("tipoLinea");
            entity.Property(e => e.TituloFila)
                .HasMaxLength(150)
                .HasColumnName("tituloFila");
            entity.Property(e => e.TmpCostesId).HasColumnName("tmpCostes_id");
        });

        modelBuilder.Entity<VwtmpCostesPercentFactDpto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwtmpCostesPercentFactDpto");

            entity.Property(e => e.Dpto).HasColumnName("dpto");
            entity.Property(e => e.EmpleadoId).HasColumnName("empleado_id");
            entity.Property(e => e.Nsvm).HasColumnName("nsvm");
            entity.Property(e => e.Porcefact).HasColumnName("PORCEFACT");
            entity.Property(e => e.Tcostes).HasColumnName("tcostes");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tipo");
            entity.Property(e => e.TipoLinea).HasColumnName("tipoLinea");
            entity.Property(e => e.TituloFila)
                .HasMaxLength(150)
                .HasColumnName("tituloFila");
            entity.Property(e => e.TmpCostesId).HasColumnName("tmpCostes_id");
        });

        modelBuilder.Entity<ZTAbono>(entity =>
        {
            entity.HasKey(e => e.AboClave)
                .HasName("PK_T_Abonos")
                .HasFillFactor(80);

            entity.ToTable("z-T_Abonos");

            entity.HasIndex(e => e.AboCfFac, "FAC").HasFillFactor(80);

            entity.Property(e => e.AboClave).HasColumnName("ABO_Clave");
            entity.Property(e => e.AboCfFac).HasColumnName("ABO_CF_FAC");
            entity.Property(e => e.AboFecha)
                .HasColumnType("datetime")
                .HasColumnName("ABO_Fecha");
            entity.Property(e => e.AboImporte)
                .HasColumnType("money")
                .HasColumnName("ABO_Importe");
            entity.Property(e => e.AboNumero)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("ABO_Numero");
        });

        modelBuilder.Entity<ZTBanco>(entity =>
        {
            entity.HasKey(e => e.BaClave)
                .HasName("PK_T_Bancos")
                .HasFillFactor(80);

            entity.ToTable("z-T_Bancos");

            entity.Property(e => e.BaClave).HasColumnName("BA_Clave");
            entity.Property(e => e.BaCodigo)
                .HasMaxLength(10)
                .HasColumnName("BA_Codigo");
            entity.Property(e => e.BaDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BA_Descripcion");
            entity.Property(e => e.BaNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BA_Nombre");
        });

        modelBuilder.Entity<ZTFacturasProductosImpuesto>(entity =>
        {
            entity.HasKey(e => e.FpiClave)
                .HasName("PK_T_FacturasProductosImpuestos")
                .HasFillFactor(80);

            entity.ToTable("z-T_FacturasProductosImpuestos");

            entity.Property(e => e.FpiClave).HasColumnName("FPI_Clave");
            entity.Property(e => e.FpiCodigo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FPI_Codigo");
            entity.Property(e => e.FpiDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FPI_Descripcion");
            entity.Property(e => e.FpiValor)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("FPI_Valor");
        });

        modelBuilder.Entity<ZTFacturasRecibidasLineasCoste>(entity =>
        {
            entity.HasKey(e => e.FrlcClave)
                .HasName("PK_T_FacturasRecibidasLineasCostes")
                .HasFillFactor(80);

            entity.ToTable("z-T_FacturasRecibidasLineasCostes");

            entity.HasIndex(e => e.FrlcCfDep, "DEP").HasFillFactor(80);

            entity.HasIndex(e => e.FrlcCfFrl, "FRL").HasFillFactor(80);

            entity.Property(e => e.FrlcClave).HasColumnName("FRLC_Clave");
            entity.Property(e => e.FrlcCfDep).HasColumnName("FRLC_CF_DEP");
            entity.Property(e => e.FrlcCfFrl).HasColumnName("FRLC_CF_FRL");
            entity.Property(e => e.FrlcTipo).HasColumnName("FRLC_Tipo");
            entity.Property(e => e.FrlcUnidad).HasColumnName("FRLC_Unidad");

            entity.HasOne(d => d.FrlcCfFrlNavigation).WithMany(p => p.ZTFacturasRecibidasLineasCostes)
                .HasForeignKey(d => d.FrlcCfFrl)
                .HasConstraintName("FK_T_FacturasRecibidasLineasCostes_T_FacturasRecibidasLineas");
        });

        modelBuilder.Entity<ZTFotosAplicacion>(entity =>
        {
            entity.HasKey(e => e.FoaClave)
                .HasName("PK_T_FotosAplicacion")
                .HasFillFactor(80);

            entity.ToTable("z-T_FotosAplicacion");

            entity.Property(e => e.FoaClave).HasColumnName("FOA_Clave");
            entity.Property(e => e.FoaDireccion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("FOA_Direccion");
        });

        modelBuilder.Entity<ZTLineasProdAlmacen>(entity =>
        {
            entity.HasKey(e => e.LpClave)
                .HasName("PK_T_LineasProdAlmacen")
                .HasFillFactor(80);

            entity.ToTable("z-T_LineasProdAlmacen");

            entity.HasIndex(e => e.LpCfAl, "AL").HasFillFactor(80);

            entity.HasIndex(e => e.LpCfPrd, "PRD").HasFillFactor(80);

            entity.Property(e => e.LpClave).HasColumnName("LP_Clave");
            entity.Property(e => e.LpCantidad).HasColumnName("LP_Cantidad");
            entity.Property(e => e.LpCfAl).HasColumnName("LP_CF_AL");
            entity.Property(e => e.LpCfPrd).HasColumnName("LP_CF_PRD");
            entity.Property(e => e.LpStockMin).HasColumnName("LP_StockMin");
        });

        modelBuilder.Entity<ZTMatricula>(entity =>
        {
            entity.HasKey(e => e.MaClave)
                .HasName("PK_Matriculas")
                .HasFillFactor(80);

            entity.ToTable("z-T_Matriculas");

            entity.Property(e => e.MaClave).HasColumnName("MA_Clave");
            entity.Property(e => e.MaCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MA_Codigo");
            entity.Property(e => e.MaDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MA_Descripcion");
        });

        modelBuilder.Entity<ZTProductosUdCompra>(entity =>
        {
            entity.HasKey(e => e.PruClave)
                .HasName("PK_T_ProductosUdCompras")
                .HasFillFactor(80);

            entity.ToTable("z-T_ProductosUdCompras");

            entity.HasIndex(e => e.PruCfPrd, "PRD").HasFillFactor(80);

            entity.Property(e => e.PruClave).HasColumnName("PRU_Clave");
            entity.Property(e => e.PruCantidad).HasColumnName("PRU_Cantidad");
            entity.Property(e => e.PruCfPrd).HasColumnName("PRU_CF_PRD");
            entity.Property(e => e.PruFecha)
                .HasColumnType("datetime")
                .HasColumnName("PRU_Fecha");
            entity.Property(e => e.PruObservaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PRU_Observaciones");
            entity.Property(e => e.PruPrecio)
                .HasColumnType("money")
                .HasColumnName("PRU_Precio");

            entity.HasOne(d => d.PruCfPrdNavigation).WithMany(p => p.ZTProductosUdCompras)
                .HasForeignKey(d => d.PruCfPrd)
                .HasConstraintName("FK_T_ProductosUdCompras_T_Productos");
        });

        modelBuilder.Entity<ZTSucursale>(entity =>
        {
            entity.HasKey(e => e.SuClave)
                .HasName("PK_T_Sucursales")
                .HasFillFactor(80);

            entity.ToTable("z-T_Sucursales");

            entity.HasIndex(e => e.SuCfBa, "BA").HasFillFactor(80);

            entity.HasIndex(e => e.SuCfPr, "PR").HasFillFactor(80);

            entity.HasIndex(e => e.SuCfTv, "TV").HasFillFactor(80);

            entity.Property(e => e.SuClave).HasColumnName("SU_Clave");
            entity.Property(e => e.SuCfBa).HasColumnName("SU_CF_BA");
            entity.Property(e => e.SuCfPr).HasColumnName("SU_CF_PR");
            entity.Property(e => e.SuCfTv).HasColumnName("SU_CF_TV");
            entity.Property(e => e.SuCgn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SU_CGN");
            entity.Property(e => e.SuCodigo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SU_Codigo");
            entity.Property(e => e.SuCp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SU_CP");
            entity.Property(e => e.SuLocalidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SU_Localidad");
            entity.Property(e => e.SuNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SU_Nombre");
            entity.Property(e => e.SuNumero)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SU_Numero");
            entity.Property(e => e.SuPiso)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SU_Piso");
            entity.Property(e => e.SuVia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SU_Via");
        });

        modelBuilder.Entity<ZTcCuentasGastosOld>(entity =>
        {
            entity.HasKey(e => e.CgClave)
                .HasName("PK_TC_CuentasGastos")
                .HasFillFactor(80);

            entity.ToTable("z-TC_CuentasGastos_Old");

            entity.Property(e => e.CgClave)
                .ValueGeneratedNever()
                .HasColumnName("CG_Clave");
            entity.Property(e => e.CgDescripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CG_Descripcion");
            entity.Property(e => e.CgNumero)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CG_Numero");
        });

        modelBuilder.Entity<ZTcCuentasIngresosOld>(entity =>
        {
            entity.HasKey(e => e.CiClave)
                .HasName("PK_TC_CuentasIngresos_Old")
                .HasFillFactor(80);

            entity.ToTable("z-TC_CuentasIngresos_Old");

            entity.Property(e => e.CiClave).HasColumnName("CI_Clave");
            entity.Property(e => e.CiDescripcion)
                .HasMaxLength(32)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CI_Descripcion");
            entity.Property(e => e.CiNumero)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CI_Numero");
        });

        modelBuilder.Entity<ZTcTiposDocumentacion>(entity =>
        {
            entity.HasKey(e => e.DocClave)
                .HasName("PK_Tipos_Documentacion")
                .HasFillFactor(80);

            entity.ToTable("z-TC_TiposDocumentacion");

            entity.Property(e => e.DocClave).HasColumnName("DOC_Clave");
            entity.Property(e => e.DocAbreviatura)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("DOC_Abreviatura");
            entity.Property(e => e.DocCodigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DOC_Codigo");
            entity.Property(e => e.DocDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DOC_Descripcion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
