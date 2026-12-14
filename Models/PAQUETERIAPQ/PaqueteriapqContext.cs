using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PAQMEX_API.Models.PAQUETERIAPQ;

public partial class PaqueteriapqContext : DbContext
{
    public PaqueteriapqContext()
    {
    }

    public PaqueteriapqContext(DbContextOptions<PaqueteriapqContext> options)
        : base(options)
    {
    }

    public virtual DbSet<RespSello> RespSellos { get; set; }

    public virtual DbSet<TbBanco> TbBancos { get; set; }

    public virtual DbSet<TbCaja> TbCajas { get; set; }

    public virtual DbSet<TbCamion> TbCamions { get; set; }

    public virtual DbSet<TbCamionMttoProg> TbCamionMttoProgs { get; set; }

    public virtual DbSet<TbCarrosDium> TbCarrosDia { get; set; }

    public virtual DbSet<TbCausaBaja> TbCausaBajas { get; set; }

    public virtual DbSet<TbCierre> TbCierres { get; set; }

    public virtual DbSet<TbCiudad> TbCiudads { get; set; }

    public virtual DbSet<TbCliente> TbClientes { get; set; }

    public virtual DbSet<TbClienteAgeVtum> TbClienteAgeVta { get; set; }

    public virtual DbSet<TbClienteConvKg> TbClienteConvKgs { get; set; }

    public virtual DbSet<TbClienteConvKgsResp> TbClienteConvKgsResps { get; set; }

    public virtual DbSet<TbClienteCred> TbClienteCreds { get; set; }

    public virtual DbSet<TbClienteEjeCtum> TbClienteEjeCta { get; set; }

    public virtual DbSet<TbClienteEmbarque> TbClienteEmbarques { get; set; }

    public virtual DbSet<TbClienteOfiCobroBorrar> TbClienteOfiCobroBorrars { get; set; }

    public virtual DbSet<TbClienteSdoVen> TbClienteSdoVens { get; set; }

    public virtual DbSet<TbClienteTransfer> TbClienteTransfers { get; set; }

    public virtual DbSet<TbColonium> TbColonia { get; set; }

    public virtual DbSet<TbComandaBorrar> TbComandaBorrars { get; set; }

    public virtual DbSet<TbComandadetBorrar> TbComandadetBorrars { get; set; }

    public virtual DbSet<TbConcepto> TbConceptos { get; set; }

    public virtual DbSet<TbConceptoVtaAct> TbConceptoVtaActs { get; set; }

    public virtual DbSet<TbConfigura> TbConfiguras { get; set; }

    public virtual DbSet<TbConvenioEspA> TbConvenioEspAs { get; set; }

    public virtual DbSet<TbConvenioEspB> TbConvenioEspBs { get; set; }

    public virtual DbSet<TbConvenioEspC> TbConvenioEspCs { get; set; }

    public virtual DbSet<TbConvenioEspD> TbConvenioEspDs { get; set; }

    public virtual DbSet<TbConvenioEspE> TbConvenioEspEs { get; set; }

    public virtual DbSet<TbCuentaCont> TbCuentaConts { get; set; }

    public virtual DbSet<TbCuentaContCr> TbCuentaContCrs { get; set; }

    public virtual DbSet<TbCuentaContVtum> TbCuentaContVta { get; set; }

    public virtual DbSet<TbCuentum> TbCuenta { get; set; }

    public virtual DbSet<TbDepartamento> TbDepartamentos { get; set; }

    public virtual DbSet<TbDesTarKg> TbDesTarKgs { get; set; }

    public virtual DbSet<TbDestino> TbDestinos { get; set; }

    public virtual DbSet<TbDestinoConv> TbDestinoConvs { get; set; }

    public virtual DbSet<TbDestinoInt> TbDestinoInts { get; set; }

    public virtual DbSet<TbDiasEntrega> TbDiasEntregas { get; set; }

    public virtual DbSet<TbDiasInhabile> TbDiasInhabiles { get; set; }

    public virtual DbSet<TbDireccion> TbDireccions { get; set; }

    public virtual DbSet<TbEmpaque> TbEmpaques { get; set; }

    public virtual DbSet<TbEmpaqueResp> TbEmpaqueResps { get; set; }

    public virtual DbSet<TbEmpleado> TbEmpleados { get; set; }

    public virtual DbSet<TbEmpresa> TbEmpresas { get; set; }

    public virtual DbSet<TbEmpresaCert> TbEmpresaCerts { get; set; }

    public virtual DbSet<TbEquivalencium> TbEquivalencia { get; set; }

    public virtual DbSet<TbEstado> TbEstados { get; set; }

    public virtual DbSet<TbEstatus> TbEstatuses { get; set; }

    public virtual DbSet<TbEstatusClienteBorrar> TbEstatusClienteBorrars { get; set; }

    public virtual DbSet<TbEstatusTr> TbEstatusTrs { get; set; }

    public virtual DbSet<TbEstatusUsu> TbEstatusUsus { get; set; }

    public virtual DbSet<TbFoliador> TbFoliadors { get; set; }

    public virtual DbSet<TbGrupoConv> TbGrupoConvs { get; set; }

    public virtual DbSet<TbGuiaAutPp> TbGuiaAutPps { get; set; }

    public virtual DbSet<TbGuiaAutSu> TbGuiaAutSus { get; set; }

    public virtual DbSet<TbGuiaCon> TbGuiaCons { get; set; }

    public virtual DbSet<TbGuiaConTemp> TbGuiaConTemps { get; set; }

    public virtual DbSet<TbGuiaDetalle> TbGuiaDetalles { get; set; }

    public virtual DbSet<TbGuiaDetalleTemp> TbGuiaDetalleTemps { get; set; }

    public virtual DbSet<TbGuiaEstatus> TbGuiaEstatuses { get; set; }

    public virtual DbSet<TbGuiaExp> TbGuiaExps { get; set; }

    public virtual DbSet<TbGuiaFtoNum> TbGuiaFtoNums { get; set; }

    public virtual DbSet<TbGuiaGuium> TbGuiaGuia { get; set; }

    public virtual DbSet<TbGuiaInventario> TbGuiaInventarios { get; set; }

    public virtual DbSet<TbGuiaPago> TbGuiaPagos { get; set; }

    public virtual DbSet<TbGuiaPp> TbGuiaPps { get; set; }

    public virtual DbSet<TbGuiaSu> TbGuiaSus { get; set; }

    public virtual DbSet<TbGuiaTemp> TbGuiaTemps { get; set; }

    public virtual DbSet<TbGuiaTimbre> TbGuiaTimbres { get; set; }

    public virtual DbSet<TbGuiasLdiario> TbGuiasLdiarios { get; set; }

    public virtual DbSet<TbGuia> TbGuias { get; set; }

    public virtual DbSet<TbHorarioVerano> TbHorarioVeranos { get; set; }

    public virtual DbSet<TbIva> TbIvas { get; set; }

    public virtual DbSet<TbKmsEntrega> TbKmsEntregas { get; set; }

    public virtual DbSet<TbMantenimiento> TbMantenimientos { get; set; }

    public virtual DbSet<TbMaterial> TbMaterials { get; set; }

    public virtual DbSet<TbMe> TbMes { get; set; }

    public virtual DbSet<TbMonedum> TbMoneda { get; set; }

    public virtual DbSet<TbMotivoCancela> TbMotivoCancelas { get; set; }

    public virtual DbSet<TbMovsContaIn> TbMovsContaIns { get; set; }

    public virtual DbSet<TbMovsCte> TbMovsCtes { get; set; }

    public virtual DbSet<TbNotaCaCr> TbNotaCaCrs { get; set; }

    public virtual DbSet<TbNotaCaCrTemp> TbNotaCaCrTemps { get; set; }

    public virtual DbSet<TbNotaCaCrTimbre> TbNotaCaCrTimbres { get; set; }

    public virtual DbSet<TbNotaCredito> TbNotaCreditos { get; set; }

    public virtual DbSet<TbOficina> TbOficinas { get; set; }

    public virtual DbSet<TbOficinaPrefijo> TbOficinaPrefijos { get; set; }

    public virtual DbSet<TbOriTarKg> TbOriTarKgs { get; set; }

    public virtual DbSet<TbPcConfirma> TbPcConfirmas { get; set; }

    public virtual DbSet<TbPrivilegio> TbPrivilegios { get; set; }

    public virtual DbSet<TbPrivilegioResp> TbPrivilegioResps { get; set; }

    public virtual DbSet<TbPrivilegioX> TbPrivilegioXes { get; set; }

    public virtual DbSet<TbPrograma> TbProgramas { get; set; }

    public virtual DbSet<TbPropietario> TbPropietarios { get; set; }

    public virtual DbSet<TbPuesto> TbPuestos { get; set; }

    public virtual DbSet<TbRegiman> TbRegimen { get; set; }

    public virtual DbSet<TbRemision> TbRemisions { get; set; }

    public virtual DbSet<TbRemisionDetalle> TbRemisionDetalles { get; set; }

    public virtual DbSet<TbReporte> TbReportes { get; set; }

    public virtual DbSet<TbRol> TbRols { get; set; }

    public virtual DbSet<TbRolResp> TbRolResps { get; set; }

    public virtual DbSet<TbRolX> TbRolXes { get; set; }

    public virtual DbSet<TbRutum> TbRuta { get; set; }

    public virtual DbSet<TbSerie> TbSeries { get; set; }

    public virtual DbSet<TbSerieFolio> TbSerieFolios { get; set; }

    public virtual DbSet<TbSucursal> TbSucursals { get; set; }

    public virtual DbSet<TbTarifa> TbTarifas { get; set; }

    public virtual DbSet<TbTarifaCc> TbTarifaCcs { get; set; }

    public virtual DbSet<TbTarifaCitum> TbTarifaCita { get; set; }

    public virtual DbSet<TbTarifaCte> TbTarifaCtes { get; set; }

    public virtual DbSet<TbTarifaCteResp> TbTarifaCteResps { get; set; }

    public virtual DbSet<TbTarifaEmpaque> TbTarifaEmpaques { get; set; }

    public virtual DbSet<TbTarifaKm> TbTarifaKms { get; set; }

    public virtual DbSet<TbTarifaKmsGranel> TbTarifaKmsGranels { get; set; }

    public virtual DbSet<TbTarifaKmsLiq> TbTarifaKmsLiqs { get; set; }

    public virtual DbSet<TbTarifaKmsLtl> TbTarifaKmsLtls { get; set; }

    public virtual DbSet<TbTarifaMan> TbTarifaMen { get; set; }

    public virtual DbSet<TbTarifaOriDe> TbTarifaOriDes { get; set; }

    public virtual DbSet<TbTarifaPaq> TbTarifaPaqs { get; set; }

    public virtual DbSet<TbTarifaPesoMin> TbTarifaPesoMins { get; set; }

    public virtual DbSet<TbTarifaPq> TbTarifaPqs { get; set; }

    public virtual DbSet<TbTarifaPromo> TbTarifaPromos { get; set; }

    public virtual DbSet<TbTarifaXempaque> TbTarifaXempaques { get; set; }

    public virtual DbSet<TbTarifaXkg> TbTarifaXkgs { get; set; }

    public virtual DbSet<TbTarifaXkgCte> TbTarifaXkgCtes { get; set; }

    public virtual DbSet<TbTarifaXkgCteResp> TbTarifaXkgCteResps { get; set; }

    public virtual DbSet<TbTarifaXkgOld> TbTarifaXkgOlds { get; set; }

    public virtual DbSet<TbTempDetGuium> TbTempDetGuia { get; set; }

    public virtual DbSet<TbTempEmplHist> TbTempEmplHists { get; set; }

    public virtual DbSet<TbTempGuiasCtrlD> TbTempGuiasCtrlDs { get; set; }

    public virtual DbSet<TbTempGuium> TbTempGuia { get; set; }

    public virtual DbSet<TbTempOficina> TbTempOficinas { get; set; }

    public virtual DbSet<TbTempProg> TbTempProgs { get; set; }

    public virtual DbSet<TbUsuAgeVtum> TbUsuAgeVta { get; set; }

    public virtual DbSet<TbUsuario> TbUsuarios { get; set; }

    public virtual DbSet<TbUsuarioEstatus> TbUsuarioEstatuses { get; set; }

    public virtual DbSet<TbUsuarioOficina> TbUsuarioOficinas { get; set; }

    public virtual DbSet<TbUsuarioResp> TbUsuarioResps { get; set; }

    public virtual DbSet<TbUsuarioX> TbUsuarioXes { get; set; }

    public virtual DbSet<TbUuidPac> TbUuidPacs { get; set; }

    public virtual DbSet<TbUuidPacOld> TbUuidPacOlds { get; set; }

    public virtual DbSet<TbUuidPrueba> TbUuidPruebas { get; set; }

    public virtual DbSet<TbViaje> TbViajes { get; set; }

    public virtual DbSet<TbViajeDetalle> TbViajeDetalles { get; set; }

    public virtual DbSet<TbZona> TbZonas { get; set; }

    public virtual DbSet<TbZonaHorario> TbZonaHorarios { get; set; }

    public virtual DbSet<VmCartaPorteChofer> VmCartaPorteChofers { get; set; }

    public virtual DbSet<VmCartaPorteClaveProdServ> VmCartaPorteClaveProdServs { get; set; }

    public virtual DbSet<VmCartaPorteGuiaDetalle> VmCartaPorteGuiaDetalles { get; set; }

    public virtual DbSet<VmCartaPorteGuium> VmCartaPorteGuia { get; set; }

    public virtual DbSet<VmCartaPorteRemolque> VmCartaPorteRemolques { get; set; }

    public virtual DbSet<VmCartaPorteUbicacionDestino> VmCartaPorteUbicacionDestinos { get; set; }

    public virtual DbSet<VmCartaPorteUbicacionOrigen> VmCartaPorteUbicacionOrigens { get; set; }

    public virtual DbSet<VmCartaPorteUnidad> VmCartaPorteUnidads { get; set; }

    public virtual DbSet<VmCartaPorteViaje> VmCartaPorteViajes { get; set; }

    // La cadena de conexión se lee de appsettings.json (ConnectionStrings:PAQUETERIAPQ).
    // Program.cs la configura con AddDbContext; esto solo aplica si el contexto se crea sin opciones.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer("Name=ConnectionStrings:PAQUETERIAPQ");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<RespSello>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("resp_Sellos");

            entity.Property(e => e.Cadenaoriginal)
                .HasMaxLength(2000)
                .HasColumnName("cadenaoriginal");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.Sello)
                .HasMaxLength(1000)
                .HasColumnName("sello");
        });

        modelBuilder.Entity<TbBanco>(entity =>
        {
            entity.HasKey(e => e.CveBanco);

            entity.ToTable("tb_banco");

            entity.Property(e => e.CveBanco).HasColumnName("Cve_banco");
            entity.Property(e => e.NomBanco)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_banco");
            entity.Property(e => e.NomLargo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_largo");
        });

        modelBuilder.Entity<TbCaja>(entity =>
        {
            entity.HasKey(e => e.NumCaja);

            entity.ToTable("tb_caja");

            entity.Property(e => e.NumCaja)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_caja");
            entity.Property(e => e.Activa).HasColumnName("activa");
            entity.Property(e => e.Altura)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CveCajaestatus).HasColumnName("CVE_CAJAESTATUS");
            entity.Property(e => e.CveOficina).HasColumnName("CVE_OFICINA");
            entity.Property(e => e.CvePaquete).HasColumnName("cve_paquete");
            entity.Property(e => e.CvePropietario).HasColumnName("cve_propietario");
            entity.Property(e => e.CveSatTipoRemolSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_TipoRemolSAT");
            entity.Property(e => e.CveTipoRemolSat).HasColumnName("cve_TipoRemolSAT");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.EjesOk).HasColumnName("EjesOK");
            entity.Property(e => e.FechaBaja)
                .HasColumnType("datetime")
                .HasColumnName("fecha_baja");
            entity.Property(e => e.FechaObser).HasColumnType("datetime");
            entity.Property(e => e.FechaUltModLl)
                .HasColumnType("datetime")
                .HasColumnName("FechaUltModLL");
            entity.Property(e => e.FolioBaja)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FotoDer)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FotoFte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FotoIzq)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FotoTra)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Gps)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GPS");
            entity.Property(e => e.Hrsactual).HasColumnName("HRSActual");
            entity.Property(e => e.IniSeg).HasColumnType("datetime");
            entity.Property(e => e.Longitud)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Marca)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta1)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta2)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta3)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta4)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta5)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta6)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta7)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarcaLlanta8)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Modelo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.NoPoliza)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NumLlanta1)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta2)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta3)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta4)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta5)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta6)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta7)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NumLlanta8)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ObserBaja)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ObserNoViaje)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("obserNoViaje");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.OriRec1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec3)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec4)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec5)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec6)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec7)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OriRec8)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Peso).HasColumnName("peso");
            entity.Property(e => e.Piso)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Placa)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Serie)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta1)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta2)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta3)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta4)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta5)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta6)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta7)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SerieLlanta8)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tipo).HasColumnName("TIPO");
            entity.Property(e => e.Usuario)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("usuario");
            entity.Property(e => e.VenceSeg).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbCamion>(entity =>
        {
            entity.HasKey(e => e.CveCamion);

            entity.ToTable("tb_Camion");

            entity.Property(e => e.CveCamion)
                .ValueGeneratedNever()
                .HasColumnName("Cve_camion");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.Autorizaviaje).HasColumnName("AUTORIZAVIAJE");
            entity.Property(e => e.Cargamin).HasColumnName("CARGAMIN");
            entity.Property(e => e.CtaConPista)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.CuentaContable)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contable");
            entity.Property(e => e.CveAseg).HasColumnName("cve_aseg");
            entity.Property(e => e.CveAsegMa).HasColumnName("cve_asegMA");
            entity.Property(e => e.CveCamionestatus).HasColumnName("CVE_CAMIONESTATUS");
            entity.Property(e => e.CveDepto).HasColumnName("cve_depto");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveOperador).HasColumnName("cve_Operador");
            entity.Property(e => e.CvePaquete).HasColumnName("cve_Paquete");
            entity.Property(e => e.CvePropietario).HasColumnName("cve_propietario");
            entity.Property(e => e.CveProveedor).HasColumnName("cve_proveedor");
            entity.Property(e => e.CveRuta).HasColumnName("cve_ruta");
            entity.Property(e => e.CveSatParteTran)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cveSAT_ParteTran");
            entity.Property(e => e.CveSatTipoCarroSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_TipoCarroSAT");
            entity.Property(e => e.CveTipoCarroSat).HasColumnName("cve_TipoCarroSAT");
            entity.Property(e => e.DescCamion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_camion");
            entity.Property(e => e.DescDepto)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_depto");
            entity.Property(e => e.FechaBaja)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_BAJA");
            entity.Property(e => e.FechaUltModLl)
                .HasColumnType("datetime")
                .HasColumnName("FechaUltModLL");
            entity.Property(e => e.Foliobaja)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Gps)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GPS");
            entity.Property(e => e.IniSeg).HasColumnType("datetime");
            entity.Property(e => e.Litros).HasColumnName("litros");
            entity.Property(e => e.Marca)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Modelo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.NoPoliza)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NoPolizaMa)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("NoPolizaMA");
            entity.Property(e => e.NomProveedor)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_proveedor");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_USUARIO");
            entity.Property(e => e.NumTarjetaCir)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ObserBaja)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Ocurre).HasColumnName("OCURRE");
            entity.Property(e => e.Permisionario).HasColumnName("PERMISIONARIO");
            entity.Property(e => e.Peso).HasColumnName("peso");
            entity.Property(e => e.PesoBrutoMax).HasColumnName("pesoBrutoMax");
            entity.Property(e => e.Placa)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Rendimiento).HasColumnName("rendimiento");
            entity.Property(e => e.Serie)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TarjetaPista)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tipo).HasColumnName("tipo");
            entity.Property(e => e.Tipo2)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.UsuAutoriza)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Usuario)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("USUARIO");
            entity.Property(e => e.VenceSeg).HasColumnType("datetime");
            entity.Property(e => e.VenceTarjetaCir).HasColumnType("datetime");
            entity.Property(e => e.VenceVerFisMec).HasColumnType("datetime");
            entity.Property(e => e.VenceVerHumo).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbCamionMttoProg>(entity =>
        {
            entity.HasKey(e => new { e.CveCamion, e.CvePaquete }).HasName("PK_tb_CamionMtto");

            entity.ToTable("tb_CamionMttoProg");

            entity.HasIndex(e => e.CveCamion, "IX_tb_CamionMtto");

            entity.Property(e => e.CveCamion).HasColumnName("Cve_camion");
            entity.Property(e => e.CvePaquete).HasColumnName("cve_Paquete");
        });

        modelBuilder.Entity<TbCarrosDium>(entity =>
        {
            entity.HasKey(e => new { e.Prefijo, e.Anio, e.Mes, e.Dia });

            entity.ToTable("tb_CarrosDia");

            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo");
            entity.Property(e => e.Anio).HasColumnName("anio");
            entity.Property(e => e.Mes).HasColumnName("mes");
            entity.Property(e => e.Dia).HasColumnName("dia");
            entity.Property(e => e.Carros).HasColumnName("carros");
        });

        modelBuilder.Entity<TbCausaBaja>(entity =>
        {
            entity.HasKey(e => e.CveCausa).HasName("PK_tb_CamionCausaBaja");

            entity.ToTable("tb_CausaBaja");

            entity.Property(e => e.CveCausa)
                .ValueGeneratedNever()
                .HasColumnName("cve_causa");
            entity.Property(e => e.DescCausa)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("desc_causa");
        });

        modelBuilder.Entity<TbCierre>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_cierre");

            entity.Property(e => e.AnioMes)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Fecha).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbCiudad>(entity =>
        {
            entity.HasKey(e => e.CveCiudad);

            entity.ToTable("tb_ciudad");

            entity.HasIndex(e => e.GpoConvenio, "idx_GpoConv");

            entity.HasIndex(e => e.Region, "idx_region");

            entity.HasIndex(e => new { e.CveCiudad, e.Region }, "idx_tb_Ciudad_CdRegion");

            entity.Property(e => e.CveCiudad)
                .ValueGeneratedNever()
                .HasColumnName("Cve_ciudad");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.CveDesTarKgs).HasColumnName("cve_DesTarKgs");
            entity.Property(e => e.CveDestinoConv).HasColumnName("cve_DestinoConv");
            entity.Property(e => e.CveEstado).HasColumnName("Cve_estado");
            entity.Property(e => e.CveEstatus).HasColumnName("Cve_estatus");
            entity.Property(e => e.CveOfiCiudad).HasColumnName("cve_ofiCiudad");
            entity.Property(e => e.Entrega).HasColumnName("ENTREGA");
            entity.Property(e => e.Latitud)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LATITUD");
            entity.Property(e => e.Longitud)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LONGITUD");
            entity.Property(e => e.NomCiudad)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_ciudad");
            entity.Property(e => e.NombreMapaWeb)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Ocurre).HasColumnName("ocurre");
            entity.Property(e => e.Region).HasColumnName("REGION");
        });

        modelBuilder.Entity<TbCliente>(entity =>
        {
            entity.HasKey(e => e.CveCliente);

            entity.ToTable("tb_Cliente");

            entity.HasIndex(e => new { e.CteRecol, e.Activo }, "IDX_CTERECOL");

            entity.HasIndex(e => new { e.CveCliente, e.PwdInternet }, "IX_Tb_cliente_PwdInternet");

            entity.HasIndex(e => e.CveAgeVta, "IX_tb_Cliente_AgeVta");

            entity.HasIndex(e => e.CveEjeCta, "IX_tb_Cliente_EjeCta");

            entity.HasIndex(e => e.Rfc, "IX_tb_Cliente_RFC");

            entity.HasIndex(e => new { e.CveCliente, e.TipoCte }, "idx_tb_Cliente_TipoCte");

            entity.HasIndex(e => e.CveEjeCob, "ix_tb_cliente_EjeCob");

            entity.Property(e => e.CveCliente)
                .ValueGeneratedNever()
                .HasColumnName("Cve_Cliente");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.ApeMat)
                .HasMaxLength(24)
                .IsUnicode(false);
            entity.Property(e => e.ApePat)
                .HasMaxLength(24)
                .IsUnicode(false);
            entity.Property(e => e.BuroCr).HasColumnName("BuroCR");
            entity.Property(e => e.Cita).HasColumnName("cita");
            entity.Property(e => e.ClasifVtas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CLASIFICACION");
            entity.Property(e => e.ClientePp).HasColumnName("ClientePP");
            entity.Property(e => e.Colonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("colonia");
            entity.Property(e => e.ColoniaRc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("coloniaRC");
            entity.Property(e => e.CondPago).HasColumnName("condPago");
            entity.Property(e => e.ContactoLlama)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cp");
            entity.Property(e => e.Cprc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CPRC");
            entity.Property(e => e.Cuadrante)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CuentaPago)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CveAgeVta).HasColumnName("cve_AgeVta");
            entity.Property(e => e.CveBanco).HasColumnName("CVE_BANCO");
            entity.Property(e => e.CveCiudad).HasColumnName("cve_ciudad");
            entity.Property(e => e.CveCiudadRc).HasColumnName("cve_ciudadRC");
            entity.Property(e => e.CveCobrador).HasColumnName("cve_cobrador");
            entity.Property(e => e.CveColonia).HasColumnName("cve_colonia");
            entity.Property(e => e.CveDireccion).HasColumnName("cve_direccion");
            entity.Property(e => e.CveEjeCob).HasColumnName("cve_EjeCob");
            entity.Property(e => e.CveEjeCta).HasColumnName("cve_EjeCta");
            entity.Property(e => e.CveEjeCtaVta).HasColumnName("Cve_EjeCtaVta");
            entity.Property(e => e.CveEjeSeg).HasColumnName("Cve_EjeSeg");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
            entity.Property(e => e.CveEstadoRc).HasColumnName("cve_estadoRC");
            entity.Property(e => e.CveGiro).HasColumnName("cve_giro");
            entity.Property(e => e.CveOfiCre).HasColumnName("cve_ofiCre");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveSatColonia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Colonia");
            entity.Property(e => e.CveSatEstado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Estado");
            entity.Property(e => e.CveSatLocalidad)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Localidad");
            entity.Property(e => e.CveSatMunicipio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Municipio");
            entity.Property(e => e.CveSatRegimenFiscal)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cveSAT_RegimenFiscal");
            entity.Property(e => e.CveSatusoCfdi)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cve_SATUsoCFDI");
            entity.Property(e => e.CveUltEntrega).HasColumnName("cve_UltEntrega");
            entity.Property(e => e.CveUsoCfdi)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("cve_UsoCFDI");
            entity.Property(e => e.CveUsuario).HasColumnName("CVE_USUARIO");
            entity.Property(e => e.DelCredCc).HasColumnName("DelCredCC");
            entity.Property(e => e.DescDocAnexo)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.DescGiro)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_giro");
            entity.Property(e => e.DescReqEnt)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_ReqEnt");
            entity.Property(e => e.DescUsoCfdi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("desc_UsoCFDI");
            entity.Property(e => e.DiasCobro)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DiasRev)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DiasTranNom)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Diastran)
                .HasMaxLength(31)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DIASTRAN");
            entity.Property(e => e.Direccion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.DireccionRc)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("direccionRC");
            entity.Property(e => e.Efectivo).HasColumnName("efectivo");
            entity.Property(e => e.Email)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EmailCc)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("emailCC");
            entity.Property(e => e.EmailEmb)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("emailEmb");
            entity.Property(e => e.EmailEmbCc)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("emailEmbCC");
            entity.Property(e => e.EmailPagos)
                .HasMaxLength(70)
                .IsUnicode(false);
            entity.Property(e => e.Encuestar).HasColumnName("encuestar");
            entity.Property(e => e.ExpedienteBuro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExpedienteLegal)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FacAbierto).HasColumnName("facAbierto");
            entity.Property(e => e.FacConCcp).HasColumnName("FacConCCP");
            entity.Property(e => e.FechaAgeVta).HasColumnType("datetime");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("fechaAlta");
            entity.Property(e => e.FechaDelCredCc).HasColumnName("FechaDelCredCC");
            entity.Property(e => e.FechaLlama).HasColumnType("datetime");
            entity.Property(e => e.Frecuente).HasColumnName("frecuente");
            entity.Property(e => e.HorarioCobro)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.LeyendaGuia)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("leyendaGuia");
            entity.Property(e => e.NoCpac).HasColumnName("NoCPAC");
            entity.Property(e => e.NoEnviaXc).HasColumnName("NoEnviaXC");
            entity.Property(e => e.Noent).HasColumnName("NOENT");
            entity.Property(e => e.NomCte)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_USUARIO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Norec).HasColumnName("NOREC");
            entity.Property(e => e.Numext)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXT");
            entity.Property(e => e.Numint)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINT");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("OBSERVACIONES");
            entity.Property(e => e.Otros).HasColumnName("OTROS");
            entity.Property(e => e.Perdida).HasColumnName("PERDIDA");
            entity.Property(e => e.PersonaEmb)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PersonaPago)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Poliza)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("poliza");
            entity.Property(e => e.PorcCpac).HasColumnName("PorcCPAC");
            entity.Property(e => e.Prorroga).HasColumnName("PRORROGA");
            entity.Property(e => e.PwdInternet)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Revisado).HasColumnName("REVISADO");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfc");
            entity.Property(e => e.Seguro).HasColumnName("seguro");
            entity.Property(e => e.Sistema).HasColumnName("sistema");
            entity.Property(e => e.SitioWeb)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Tel1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tel1");
            entity.Property(e => e.Tel2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tel2");
            entity.Property(e => e.Transferencia).HasColumnName("TRANSFERENCIA");
            entity.Property(e => e.Visible)
                .HasDefaultValue(true)
                .HasColumnName("VISIBLE");
        });

        modelBuilder.Entity<TbClienteAgeVtum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_ClienteAgeVta");

            entity.HasIndex(e => e.CveCliente, "IX_tb_ClienteAgeVta");

            entity.HasIndex(e => e.CveAgeVta, "IX_tb_ClienteAgeVta_1");

            entity.Property(e => e.CveAgeVta).HasColumnName("cve_AgeVta");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveUsuAsigna).HasColumnName("cve_UsuAsigna");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.NomUsuAsigna)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_usuAsigna");
        });

        modelBuilder.Entity<TbClienteConvKg>(entity =>
        {
            entity.HasKey(e => e.CveCliente);

            entity.ToTable("tb_ClienteConvKgs");

            entity.HasIndex(e => e.Clasif, "tb_ClienetConvKgs_Clasif");

            entity.Property(e => e.CveCliente)
                .ValueGeneratedNever()
                .HasColumnName("cve_cliente");
            entity.Property(e => e.Clasif).HasColumnName("CLASIF");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Tipo).HasDefaultValue((byte)0);
        });

        modelBuilder.Entity<TbClienteConvKgsResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_ClienteConvKgs_RESP");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
        });

        modelBuilder.Entity<TbClienteCred>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_ClienteCred");

            entity.HasIndex(e => e.CveCliente, "IX_tb_ClienteCred");

            entity.HasIndex(e => e.CveUsuario, "IX_tb_ClienteCred_1");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.FechaCred)
                .HasColumnType("datetime")
                .HasColumnName("fechaCred");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
        });

        modelBuilder.Entity<TbClienteEjeCtum>(entity =>
        {
            entity.HasKey(e => new { e.CveCliente, e.CveEjeCta, e.Tipo });

            entity.ToTable("tb_ClienteEjeCta");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveEjeCta).HasColumnName("cve_EjeCta");
            entity.Property(e => e.Tipo).HasColumnName("TIPO");
            entity.Property(e => e.Fechaasig)
                .HasColumnType("datetime")
                .HasColumnName("FECHAASIG");
        });

        modelBuilder.Entity<TbClienteEmbarque>(entity =>
        {
            entity.HasKey(e => e.CveEmbarque);

            entity.ToTable("tb_ClienteEmbarque");

            entity.HasIndex(e => e.CveCliente, "IX_tb_ClienteEmbarque_Cte");

            entity.Property(e => e.CveEmbarque)
                .ValueGeneratedNever()
                .HasColumnName("Cve_Embarque");
            entity.Property(e => e.Colonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("colonia");
            entity.Property(e => e.Cp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cp");
            entity.Property(e => e.CveCiudad).HasColumnName("cve_ciudad");
            entity.Property(e => e.CveCliente).HasColumnName("Cve_Cliente");
            entity.Property(e => e.CveColonia).HasColumnName("cve_colonia");
            entity.Property(e => e.CveDireccion).HasColumnName("cve_direccion");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
            entity.Property(e => e.CveSatColonia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Colonia");
            entity.Property(e => e.CveSatEstado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Estado");
            entity.Property(e => e.CveSatLocalidad)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Localidad");
            entity.Property(e => e.CveSatMunicipio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Municipio");
            entity.Property(e => e.Direccion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Foranea).HasColumnName("foranea");
            entity.Property(e => e.NumExt)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumInt)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tel1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tel1");
            entity.Property(e => e.Tel2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tel2");
        });

        modelBuilder.Entity<TbClienteOfiCobroBorrar>(entity =>
        {
            entity.HasKey(e => new { e.CveCliente, e.CveOficina }).HasName("PK_tb_ClienteOfoCobro");

            entity.ToTable("tb_ClienteOfiCobro_borrar");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
        });

        modelBuilder.Entity<TbClienteSdoVen>(entity =>
        {
            entity.HasKey(e => e.CveClientesdoVen);

            entity.ToTable("tb_ClienteSdoVen");

            entity.HasIndex(e => e.CveCliente, "idx_tb_ClienteSdoVen_cveCliente");

            entity.Property(e => e.CveClientesdoVen)
                .ValueGeneratedNever()
                .HasColumnName("cve_clientesdoVen");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
        });

        modelBuilder.Entity<TbClienteTransfer>(entity =>
        {
            entity.HasKey(e => new { e.CveCliente, e.Cuenta }).HasName("PK__tb_Clien__8D84865C7C4554E3");

            entity.ToTable("tb_ClienteTransfer");

            entity.HasIndex(e => new { e.CveCliente, e.Tipo }, "IDX_tb_ClienteTransferCteTipo");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.Cuenta)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cuenta");
            entity.Property(e => e.CveBanco).HasColumnName("cve_banco");
            entity.Property(e => e.NomBanco)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_banco");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TbColonium>(entity =>
        {
            entity.HasKey(e => e.CveColonia);

            entity.ToTable("tb_colonia");

            entity.HasIndex(e => new { e.CveEstado, e.CveCiudad, e.NomColonia }, "IX_tb_colonia");

            entity.Property(e => e.CveColonia)
                .ValueGeneratedNever()
                .HasColumnName("Cve_colonia");
            entity.Property(e => e.Codpostal)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODPOSTAL");
            entity.Property(e => e.Codzona)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODZONA");
            entity.Property(e => e.Cp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cp");
            entity.Property(e => e.Cuadrante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CUADRANTE");
            entity.Property(e => e.CveCiudad).HasColumnName("cve_ciudad");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
            entity.Property(e => e.NomColonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_colonia");
        });

        modelBuilder.Entity<TbComandaBorrar>(entity =>
        {
            entity.HasKey(e => e.CveComanda).HasName("PK_TB_COMANDA");

            entity.ToTable("TB_COMANDA_BORRAR");

            entity.Property(e => e.CveComanda).HasColumnName("cve_comanda");
            entity.Property(e => e.Camara).HasDefaultValue(0L);
            entity.Property(e => e.Condiciones)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CveCamion)
                .HasDefaultValue(0)
                .HasColumnName("cve_camion");
            entity.Property(e => e.CveOperador)
                .HasDefaultValue(0)
                .HasColumnName("cve_operador");
            entity.Property(e => e.CveUsuario)
                .HasDefaultValue(0)
                .HasColumnName("cve_usuario");
            entity.Property(e => e.Estibable)
                .HasDefaultValue(false)
                .HasColumnName("estibable");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Foto)
                .HasColumnType("image")
                .HasColumnName("foto");
            entity.Property(e => e.MciaCondicion).HasDefaultValue(false);
            entity.Property(e => e.NomOperador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_operador");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Rampa)
                .HasDefaultValue(0L)
                .HasColumnName("rampa");
            entity.Property(e => e.Recoleccion)
                .HasDefaultValue(false)
                .HasColumnName("recoleccion");
        });

        modelBuilder.Entity<TbComandadetBorrar>(entity =>
        {
            entity.HasKey(e => e.CveComandaDet).HasName("PK_TB_COMANDADET");

            entity.ToTable("TB_COMANDADET_BORRAR");

            entity.Property(e => e.CveComandaDet).HasColumnName("cve_comandaDet");
            entity.Property(e => e.Alto)
                .HasDefaultValue(0.0)
                .HasColumnName("alto");
            entity.Property(e => e.Ancho)
                .HasDefaultValue(0.0)
                .HasColumnName("ancho");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(0)
                .HasColumnName("cantidad");
            entity.Property(e => e.Contenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.CveComanda)
                .HasDefaultValue(0L)
                .HasColumnName("cve_comanda");
            entity.Property(e => e.CveEmpaque)
                .HasDefaultValue(0)
                .HasColumnName("cve_empaque");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.KgsReal).HasDefaultValue(0.0);
            entity.Property(e => e.KgsVolTot).HasDefaultValue(0.0);
            entity.Property(e => e.Largo)
                .HasDefaultValue(0.0)
                .HasColumnName("largo");
        });

        modelBuilder.Entity<TbConcepto>(entity =>
        {
            entity.HasKey(e => e.CveConcepto);

            entity.ToTable("tb_concepto");

            entity.HasIndex(e => e.Orden, "IX_tb_concepto_Orden");

            entity.Property(e => e.CveConcepto)
                .ValueGeneratedNever()
                .HasColumnName("Cve_concepto");
            entity.Property(e => e.CuentaContable)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("cuenta_contable");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveProveedor).HasColumnName("cve_proveedor");
            entity.Property(e => e.Deduccion).HasColumnName("DEDUCCION");
            entity.Property(e => e.DescConcepto)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_concepto");
            entity.Property(e => e.Orden).HasColumnName("ORDEN");
            entity.Property(e => e.Prestamo).HasColumnName("PRESTAMO");
        });

        modelBuilder.Entity<TbConceptoVtaAct>(entity =>
        {
            entity.HasKey(e => e.CveConcepto);

            entity.ToTable("tb_ConceptoVtaAct");

            entity.Property(e => e.CveConcepto)
                .ValueGeneratedNever()
                .HasColumnName("cve_concepto");
            entity.Property(e => e.CveProdServSat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cve_prodServSAT");
            entity.Property(e => e.DescConcepto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("desc_concepto");
            entity.Property(e => e.DescProdServSat)
                .HasMaxLength(200)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("desc_prodServSAT");
            entity.Property(e => e.Gravable).HasColumnName("gravable");
            entity.Property(e => e.UniMed)
                .HasMaxLength(8)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbConfigura>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_configura");

            entity.Property(e => e.ArchivoCerQuitar)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("ArchivoCer-QUITAR");
            entity.Property(e => e.ArchivoKeyQuitar)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("archivoKEY-QUITAR");
            entity.Property(e => e.BancoCobEdoCta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CedulaQuitar)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Cedula-QUITAR");
            entity.Property(e => e.CertificadoQuitar)
                .HasColumnType("text")
                .HasColumnName("Certificado-QUITAR");
            entity.Property(e => e.ColoniaQuitar)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("COLONIA-QUITAR");
            entity.Property(e => e.ConsecPp).HasColumnName("ConsecPP");
            entity.Property(e => e.CpQuitar)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CP-QUITAR");
            entity.Property(e => e.CuentaCobEdoCta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CveCiudadQuitar).HasColumnName("CVE_CIUDAD-QUITAR");
            entity.Property(e => e.CveClienteTarMinCon).HasColumnName("cve_clienteTarMinCon");
            entity.Property(e => e.CveCuentaCob).HasColumnName("cve_CuentaCob");
            entity.Property(e => e.CveEmpaquePromo).HasColumnName("cve_empaquePromo");
            entity.Property(e => e.CveEmpresa).HasColumnName("CVE_EMPRESA");
            entity.Property(e => e.CveEstadoQuitar).HasColumnName("CVE_ESTADO-QUITAR");
            entity.Property(e => e.CveEstatusTraNc).HasColumnName("cve_EstatusTraNC");
            entity.Property(e => e.CveSatTipoPerm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CveSAT_TipoPerm");
            entity.Property(e => e.CveTipoPermSat).HasColumnName("Cve_TipoPermSAT");
            entity.Property(e => e.CveUsuChqDev).HasColumnName("cve_UsuChqDev");
            entity.Property(e => e.DescEstatusTraNc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_EstatusTraNC");
            entity.Property(e => e.DirFotosGuias)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.EmailCobEdoCta)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EntregasApp).HasColumnName("EntregasAPP");
            entity.Property(e => e.Enviafoliocamara).HasColumnName("ENVIAFOLIOCAMARA");
            entity.Property(e => e.FechaPagos).HasColumnType("datetime");
            entity.Property(e => e.Fletecamion).HasColumnName("FLETECAMION");
            entity.Property(e => e.Fletecta).HasColumnName("FLETECTA");
            entity.Property(e => e.GeneraCfdi4).HasColumnName("GeneraCFDI4");
            entity.Property(e => e.Impresoraetiq)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("IMPRESORAETIQ");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.KeyCob)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("keyCob");
            entity.Property(e => e.LeyendaCob)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("LeyendaCOB");
            entity.Property(e => e.LigaRepInt)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LinkRecol)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Logo2)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LogoQuitar)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Logo-QUITAR");
            entity.Property(e => e.Lugar)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("lugar");
            entity.Property(e => e.Maniobras)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("maniobras");
            entity.Property(e => e.Mensaje)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("MENSAJE");
            entity.Property(e => e.MensajeIni)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("mensajeIni");
            entity.Property(e => e.MesesCapNdisel).HasColumnName("MesesCapNDisel");
            entity.Property(e => e.MsgIni).HasMaxLength(400);
            entity.Property(e => e.NomCiudadQuitar)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_CIUDAD-QUITAR");
            entity.Property(e => e.NomCorto)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NomEmpresa)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_empresa");
            entity.Property(e => e.NomEstadoQuitar)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_ESTADO-QUITAR");
            entity.Property(e => e.NomUsuChqDev)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_UsuChqDev");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.NumeroCertificadoQuitar)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NumeroCertificado-QUITAR");
            entity.Property(e => e.NumextQuitar)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXT-QUITAR");
            entity.Property(e => e.NumintQuitar)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINT-QUITAR");
            entity.Property(e => e.PasswordLlaveQuitar)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("PasswordLlave-QUITAR");
            entity.Property(e => e.PathFotoCaja)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PathFotoEmp)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PathGuias)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("pathGuias");
            entity.Property(e => e.PermisoSct)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PermisoSCT");
            entity.Property(e => e.PorcCpac).HasColumnName("PorcCPAC");
            entity.Property(e => e.Puerto)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PUERTO");
            entity.Property(e => e.Puertousb)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PUERTOUSB");
            entity.Property(e => e.PwdAutDiasV)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PwdAutLiq)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PwdCierrePagos)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RepresentanteQuitar)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("representante-QUITAR");
            entity.Property(e => e.RetImss).HasColumnName("RetIMSS");
            entity.Property(e => e.RetIsss).HasColumnName("RetISSS");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcQuitar)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RFC-QUITAR");
            entity.Property(e => e.RfccertificadoQuitar)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFCCertificado-QUITAR");
            entity.Property(e => e.TelsQuitar)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tels-QUITAR");
            entity.Property(e => e.Version).HasColumnName("VERSION");
            entity.Property(e => e.VersionCcp).HasColumnName("VersionCCP");
            entity.Property(e => e.VersionTra).HasColumnName("VERSIOnTRA");
            entity.Property(e => e.VersionXml)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("VersionXML");
            entity.Property(e => e.VigenciaDesdeQuitar)
                .HasColumnType("datetime")
                .HasColumnName("VigenciaDesde-QUITAR");
            entity.Property(e => e.VigenciaHastaQuitar)
                .HasColumnType("datetime")
                .HasColumnName("VigenciaHasta-QUITAR");
        });

        modelBuilder.Entity<TbConvenioEspA>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_ConvenioEspA_1");

            entity.ToTable("tb_ConvenioEspA");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbConvenioEspB>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_ConvenioEspB_1");

            entity.ToTable("tb_ConvenioEspB");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbConvenioEspC>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_ConvenioEspC_1");

            entity.ToTable("tb_ConvenioEspC");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbConvenioEspD>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_ConvenioEspD_1");

            entity.ToTable("tb_ConvenioEspD");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbConvenioEspE>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_ConvenioEspE_1");

            entity.ToTable("tb_ConvenioEspE");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbCuentaCont>(entity =>
        {
            entity.HasKey(e => e.CveCuentaCont);

            entity.ToTable("tb_CuentaCont");

            entity.HasIndex(e => e.CuentaCont, "IX_tb_CuentaCont_CC");

            entity.Property(e => e.CveCuentaCont)
                .ValueGeneratedNever()
                .HasColumnName("cve_cuentaCont");
            entity.Property(e => e.CuentaCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("cuentaCont");
            entity.Property(e => e.CuentaContCr)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("cuentaContCR");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.DescCuentaCont)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_cuentaCont");
            entity.Property(e => e.DescCuentaContCr)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_CuentaContCR");
            entity.Property(e => e.NomCuentaCont)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nom_cuentaCont");
            entity.Property(e => e.NomCuentaContCr)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nom_CuentaContCR");
        });

        modelBuilder.Entity<TbCuentaContCr>(entity =>
        {
            entity.HasKey(e => e.CveCuentaContCr);

            entity.ToTable("tb_CuentaContCR");

            entity.HasIndex(e => e.CuentaCont, "IX_tb_CuentaContCR_CC");

            entity.Property(e => e.CveCuentaContCr)
                .ValueGeneratedNever()
                .HasColumnName("cve_cuentaContCR");
            entity.Property(e => e.CuentaCont)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("cuentaCont");
            entity.Property(e => e.CveCuentaCont).HasColumnName("cve_cuentaCont");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.DescCuentaCont)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_cuentaCont");
            entity.Property(e => e.NomCuentaCont)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nom_cuentaCont");
        });

        modelBuilder.Entity<TbCuentaContVtum>(entity =>
        {
            entity.HasKey(e => e.CveOficina);

            entity.ToTable("tb_CuentaContVta");

            entity.Property(e => e.CveOficina)
                .ValueGeneratedNever()
                .HasColumnName("cve_oficina");
            entity.Property(e => e.CuentaContF)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contF");
            entity.Property(e => e.CuentaContIva)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contIVA");
            entity.Property(e => e.CuentaContNcr)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("cuentaContNCR");
            entity.Property(e => e.CuentaContO)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contO");
            entity.Property(e => e.CuentaContRe)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contRE");
            entity.Property(e => e.CuentaContRiva)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contRIVA");
            entity.Property(e => e.CuentaContS)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contS");
            entity.Property(e => e.CuentaContV)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contV");
            entity.Property(e => e.DescCuentaContNcr)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_CuentaContNCR");
            entity.Property(e => e.DescripcionF)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionF");
            entity.Property(e => e.DescripcionIva)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionIVA");
            entity.Property(e => e.DescripcionO)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionO");
            entity.Property(e => e.DescripcionRe)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionRE");
            entity.Property(e => e.DescripcionRiva)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionRIVA");
            entity.Property(e => e.DescripcionS)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionS");
            entity.Property(e => e.DescripcionV)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("descripcionV");
            entity.Property(e => e.NomCuentaContNcr)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nom_CuentaContNCR");
            entity.Property(e => e.NombreF)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreF");
            entity.Property(e => e.NombreIva)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreIVA");
            entity.Property(e => e.NombreO)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreO");
            entity.Property(e => e.NombreRe)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreRE");
            entity.Property(e => e.NombreRiva)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreRIVA");
            entity.Property(e => e.NombreS)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreS");
            entity.Property(e => e.NombreV)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nombreV");
        });

        modelBuilder.Entity<TbCuentum>(entity =>
        {
            entity.HasKey(e => e.CveCuenta);

            entity.ToTable("tb_cuenta");

            entity.HasIndex(e => e.NumeroCuenta, "IX_tb_cuenta_NC");

            entity.Property(e => e.CveCuenta).HasColumnName("Cve_cuenta");
            entity.Property(e => e.CuentaContable)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("cuenta_contable");
            entity.Property(e => e.CveBanco).HasColumnName("cve_banco");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveSucursal).HasColumnName("cve_sucursal");
            entity.Property(e => e.Formato)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("formato");
            entity.Property(e => e.Leyenda)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("leyenda");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.NumeroCuenta)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("numero_cuenta");
            entity.Property(e => e.SaldoActual).HasColumnName("saldo_actual");
            entity.Property(e => e.SaldoConciliado).HasColumnName("saldo_conciliado");
            entity.Property(e => e.SaldoInicial).HasColumnName("saldo_inicial");
            entity.Property(e => e.SiguienteCheque).HasColumnName("siguiente_cheque");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.TipoCuenta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("tipo_cuenta");
            entity.Property(e => e.TotalAbonos).HasColumnName("total_abonos");
            entity.Property(e => e.TotalAbonosTr).HasColumnName("total_abonosTR");
            entity.Property(e => e.TotalCargos).HasColumnName("total_cargos");
            entity.Property(e => e.TotalCargosTr).HasColumnName("total_cargosTR");
        });

        modelBuilder.Entity<TbDepartamento>(entity =>
        {
            entity.HasKey(e => e.CveDepto);

            entity.ToTable("tb_Departamento");

            entity.Property(e => e.CveDepto)
                .ValueGeneratedNever()
                .HasColumnName("Cve_depto");
            entity.Property(e => e.DescDepto)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_depto");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PREFIJO");
        });

        modelBuilder.Entity<TbDesTarKg>(entity =>
        {
            entity.HasKey(e => e.CveDesTarKgs).HasName("PK_tb_DesTarKgs:");

            entity.ToTable("tb_DesTarKgs");

            entity.Property(e => e.CveDesTarKgs).HasColumnName("cve_DesTarKgs");
            entity.Property(e => e.CveOrigen).HasColumnName("cve_origen");
            entity.Property(e => e.DescDesTarKgs)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("desc_DesTarKgs");
        });

        modelBuilder.Entity<TbDestino>(entity =>
        {
            entity.HasKey(e => e.CveDestino);

            entity.ToTable("tb_Destino");

            entity.Property(e => e.CveDestino)
                .ValueGeneratedNever()
                .HasColumnName("Cve_destino");
            entity.Property(e => e.DescDestino)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_destino");
        });

        modelBuilder.Entity<TbDestinoConv>(entity =>
        {
            entity.HasKey(e => e.CveDestinoConv);

            entity.ToTable("tb_DestinoConv");

            entity.Property(e => e.CveDestinoConv)
                .ValueGeneratedNever()
                .HasColumnName("cve_DestinoConv");
            entity.Property(e => e.DescDestinoConv)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_DestinoConv");
        });

        modelBuilder.Entity<TbDestinoInt>(entity =>
        {
            entity.HasKey(e => new { e.CveOfiOri, e.CveCiudadDes }).HasName("PK_tb_DestinosInt");

            entity.ToTable("tb_DestinoInt");

            entity.Property(e => e.CveOfiOri).HasColumnName("cve_OfiOri");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_CiudadDes");
            entity.Property(e => e.CveOfiInt).HasColumnName("cve_OfiInt");
        });

        modelBuilder.Entity<TbDiasEntrega>(entity =>
        {
            entity.HasKey(e => new { e.CveOficinaOri, e.CveOficinaDes });

            entity.ToTable("tb_DiasEntrega");

            entity.Property(e => e.CveOficinaOri).HasColumnName("cve_oficinaOri");
            entity.Property(e => e.CveOficinaDes).HasColumnName("cve_OficinaDes");
            entity.Property(e => e.Dias).HasColumnName("dias");
        });

        modelBuilder.Entity<TbDiasInhabile>(entity =>
        {
            entity.HasKey(e => e.Fecha);

            entity.ToTable("tb_DiasInhabiles");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbDireccion>(entity =>
        {
            entity.HasKey(e => e.CveDireccion);

            entity.ToTable("tb_direccion");

            entity.HasIndex(e => new { e.CveEstado, e.CveCiudad, e.CveColonia }, "IX_tb_direccion");

            entity.HasIndex(e => new { e.CveEstado, e.CveCiudad, e.CveColonia, e.Calle }, "Idx_CdEdoCOLcalle");

            entity.HasIndex(e => new { e.CveCiudad, e.CveEstado, e.NomColonia, e.Calle }, "ix_tb_DIRECCION_CdEdoDir");

            entity.Property(e => e.CveDireccion)
                .ValueGeneratedNever()
                .HasColumnName("Cve_direccion");
            entity.Property(e => e.Calle)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("calle");
            entity.Property(e => e.Codpostal)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODPOSTAL");
            entity.Property(e => e.Codzona)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODZONA");
            entity.Property(e => e.Cp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cp");
            entity.Property(e => e.Cuadrante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CUADRANTE");
            entity.Property(e => e.CveCiudad).HasColumnName("cve_ciudad");
            entity.Property(e => e.CveColonia).HasColumnName("cve_colonia");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
            entity.Property(e => e.CveOperador).HasColumnName("CVE_OPERADOR");
            entity.Property(e => e.CveSupervisor).HasColumnName("CVE_SUPERVISOR");
            entity.Property(e => e.NomColonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_colonia");
        });

        modelBuilder.Entity<TbEmpaque>(entity =>
        {
            entity.HasKey(e => e.CveEmpaque);

            entity.ToTable("tb_Empaque");

            entity.HasIndex(e => e.Codigo, "IX_tb_Empaque");

            entity.HasIndex(e => new { e.CveEmpaque, e.Tipo }, "ix_tb_empaque_CveEmpaque_Tipo");

            entity.Property(e => e.CveEmpaque)
                .ValueGeneratedNever()
                .HasColumnName("Cve_empaque");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.Alto).HasColumnName("alto");
            entity.Property(e => e.Ancho).HasColumnName("ancho");
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codigo");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.Largo).HasColumnName("largo");
            entity.Property(e => e.Peso).HasColumnName("PESO");
            entity.Property(e => e.PesoMax).HasColumnName("pesoMax");
            entity.Property(e => e.Pesomin).HasColumnName("PESOMIN");
            entity.Property(e => e.Preciomin).HasColumnName("PRECIOMIN");
        });

        modelBuilder.Entity<TbEmpaqueResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_Empaque_resp");

            entity.Property(e => e.Alto).HasColumnName("alto");
            entity.Property(e => e.Ancho).HasColumnName("ancho");
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("codigo");
            entity.Property(e => e.CveEmpaque).HasColumnName("Cve_empaque");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.Largo).HasColumnName("largo");
            entity.Property(e => e.Peso).HasColumnName("PESO");
            entity.Property(e => e.PesoMax).HasColumnName("pesoMax");
            entity.Property(e => e.Pesomin).HasColumnName("PESOMIN");
            entity.Property(e => e.Preciomin).HasColumnName("PRECIOMIN");
        });

        modelBuilder.Entity<TbEmpleado>(entity =>
        {
            entity.HasKey(e => e.CveEmpleado);

            entity.ToTable("tb_Empleado");

            entity.HasIndex(e => e.Tipo, "IX_tb_Empleado_T");

            entity.Property(e => e.CveEmpleado)
                .ValueGeneratedNever()
                .HasColumnName("Cve_empleado");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.Apellido)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("apellido");
            entity.Property(e => e.AptoMedico)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("celular");
            entity.Property(e => e.CelularPersonal)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Colonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("colonia");
            entity.Property(e => e.Cp)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cp");
            entity.Property(e => e.Cuadrante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cuadrante");
            entity.Property(e => e.CuentaContable)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Cuenta_contable");
            entity.Property(e => e.CveColonia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Cve_Colonia");
            entity.Property(e => e.CveDepto).HasColumnName("CVE_DEPTO");
            entity.Property(e => e.CveEmpresa).HasColumnName("cve_empresa");
            entity.Property(e => e.CveEstado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Cve_Estado");
            entity.Property(e => e.CveLocalidad)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Cve_Localidad");
            entity.Property(e => e.CveMotivoBaja).HasColumnName("cve_MotivoBaja");
            entity.Property(e => e.CveMunicipio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Cve_Municipio");
            entity.Property(e => e.CveOficina).HasColumnName("CVE_OFICINA");
            entity.Property(e => e.CveOperador).HasColumnName("CVE_OPERADOR");
            entity.Property(e => e.CvePuesto).HasColumnName("CVE_PUESTO");
            entity.Property(e => e.CveSupervisor).HasColumnName("cve_supervisor");
            entity.Property(e => e.CveUsuBaja).HasColumnName("cve_usuBaja");
            entity.Property(e => e.CveUsuReactiva).HasColumnName("cve_usuReactiva");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.Deduccion).HasColumnName("DEDUCCION");
            entity.Property(e => e.DescMotivoBaja)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_MotivoBaja");
            entity.Property(e => e.DirFotosGuias)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.ExpProbLaboral)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.FechaBajaSis).HasColumnType("datetime");
            entity.Property(e => e.FechaIng)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_ING");
            entity.Property(e => e.FechaPreBaja).HasColumnType("datetime");
            entity.Property(e => e.Foto)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FOTO");
            entity.Property(e => e.IdAppEnt)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Infonavit).HasColumnName("INFONAVIT");
            entity.Property(e => e.LicProbLaboral)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Licencia)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("LICENCIA");
            entity.Property(e => e.MontoXkm).HasColumnName("MontoXKm");
            entity.Property(e => e.NomEmpleado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_empleado");
            entity.Property(e => e.NomEstado)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nom_Estado");
            entity.Property(e => e.NomLocalidad)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nom_Localidad");
            entity.Property(e => e.NomMunicipio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nom_Municipio");
            entity.Property(e => e.NomSupervisor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_supervisor");
            entity.Property(e => e.NomUsuBaja)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuBaja");
            entity.Property(e => e.NomUsuPreBaja)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NomUsu_PreBaja");
            entity.Property(e => e.NomUsuReactiva)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuReactiva");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Nss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NSS");
            entity.Property(e => e.NumNomina).HasColumnName("NUM_NOMINA");
            entity.Property(e => e.Numext)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXT");
            entity.Property(e => e.Numint)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINT");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.OrdenOper).HasColumnType("decimal(7, 2)");
            entity.Property(e => e.PagoXviaje).HasColumnName("PagoXViaje");
            entity.Property(e => e.Pdfexp).HasColumnName("PDFExp");
            entity.Property(e => e.Percepcion).HasColumnName("PERCEPCION");
            entity.Property(e => e.Recoleccion).HasColumnName("recoleccion");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("rfc");
            entity.Property(e => e.Tels)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("TELS");
            entity.Property(e => e.Tipo).HasColumnName("tipo");
            entity.Property(e => e.Vigencialic)
                .HasColumnType("datetime")
                .HasColumnName("VIGENCIALIC");
        });

        modelBuilder.Entity<TbEmpresa>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_empresa");

            entity.Property(e => e.AgenteIdtimbra)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("AgenteIDTimbra");
            entity.Property(e => e.ArchivoCer)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ArchivoCer33)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("ArchivoCER33");
            entity.Property(e => e.ArchivoKey)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("archivoKEY");
            entity.Property(e => e.ArchivoKey33)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("ArchivoKEY33");
            entity.Property(e => e.Cedula)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Certificado).HasColumnType("text");
            entity.Property(e => e.Colonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("COLONIA");
            entity.Property(e => e.ConsecPp).HasColumnName("ConsecPP");
            entity.Property(e => e.Cp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CP");
            entity.Property(e => e.CveCiudad).HasColumnName("CVE_CIUDAD");
            entity.Property(e => e.CveCuentaCob).HasColumnName("cve_CuentaCob");
            entity.Property(e => e.CveEmpresa).HasColumnName("CVE_EMPRESA");
            entity.Property(e => e.CveEstado).HasColumnName("CVE_ESTADO");
            entity.Property(e => e.CveRegimen)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Cve_Regimen");
            entity.Property(e => e.DescFlete)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DescRegimen)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Desc_Regimen");
            entity.Property(e => e.Direccion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Enviafoliocamara).HasColumnName("ENVIAFOLIOCAMARA");
            entity.Property(e => e.FechaPagos).HasColumnType("datetime");
            entity.Property(e => e.Fletecamion).HasColumnName("FLETECAMION");
            entity.Property(e => e.Fletecta).HasColumnName("FLETECTA");
            entity.Property(e => e.Impresoraetiq)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("IMPRESORAETIQ");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.KeyCob)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("keyCob");
            entity.Property(e => e.LeyendaSeg)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LigaRepInt)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.LinkRecol)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Logo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Logo2)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Lugar)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("lugar");
            entity.Property(e => e.Maniobras)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("maniobras");
            entity.Property(e => e.Mensaje)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("MENSAJE");
            entity.Property(e => e.MensajeIni)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("mensajeIni");
            entity.Property(e => e.NomCiudad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_CIUDAD");
            entity.Property(e => e.NomCorto)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NomEmisor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.NomEstado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_ESTADO");
            entity.Property(e => e.NomServer)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.NumeroCertificado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Numext)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXT");
            entity.Property(e => e.Numint)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINT");
            entity.Property(e => e.PassTimbra)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Passpfx)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PASSPFX");
            entity.Property(e => e.PasswordLlave)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PasswordLlave33)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PathFotoCaja)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PathFotoEmp)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PathGuias)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("pathGuias");
            entity.Property(e => e.ProdSatFleteCc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ProdSatFleteCC");
            entity.Property(e => e.ProdSatSeguro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ProdSatflete)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ProdSATFlete");
            entity.Property(e => e.Puerto)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PUERTO");
            entity.Property(e => e.Puertousb)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PUERTOUSB");
            entity.Property(e => e.PwdAutDiasV)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PwdAutLiq)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PwdCierrePagos)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Representante)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("representante");
            entity.Property(e => e.RetImss).HasColumnName("RetIMSS");
            entity.Property(e => e.RetIsss).HasColumnName("RetISSS");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RFC");
            entity.Property(e => e.RfcEmisor)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.Rfccertificado)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFCCertificado");
            entity.Property(e => e.SoftwareIdtimbra)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SoftwareIDTimbra");
            entity.Property(e => e.TarifaXkgs).HasColumnName("TarifaXKgs");
            entity.Property(e => e.Tels)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tels");
            entity.Property(e => e.UnidadMedidaSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UnidadMedidaSAT");
            entity.Property(e => e.UserTimbra)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Version).HasColumnName("VERSION");
            entity.Property(e => e.VersionTra).HasColumnName("VERSIOnTRA");
            entity.Property(e => e.VersionXml)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("VersionXML");
            entity.Property(e => e.VigenciaDesde).HasColumnType("datetime");
            entity.Property(e => e.VigenciaHasta).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbEmpresaCert>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_empresaCert");

            entity.HasIndex(e => new { e.FechaIni, e.FechaFin }, "idx_EMpresaCert_Fechas");

            entity.Property(e => e.ArchivoCer33)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("ArchivoCER33");
            entity.Property(e => e.ArchivoKey33)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("ArchivoKEY33");
            entity.Property(e => e.Certificado).HasColumnType("text");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaIni).HasColumnType("datetime");
            entity.Property(e => e.NumeroCertificado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PasswordLlave33)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbEquivalencium>(entity =>
        {
            entity.HasKey(e => new { e.CveOficina, e.PesoIni, e.PesoFin });

            entity.ToTable("tb_Equivalencia");

            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.PesoAcobrar).HasColumnName("PesoACobrar");
        });

        modelBuilder.Entity<TbEstado>(entity =>
        {
            entity.HasKey(e => e.CveEstado);

            entity.ToTable("tb_estado");

            entity.Property(e => e.CveEstado)
                .ValueGeneratedNever()
                .HasColumnName("Cve_estado");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.NomEstado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_estado");
        });

        modelBuilder.Entity<TbEstatus>(entity =>
        {
            entity.HasKey(e => e.CveEstatus);

            entity.ToTable("tb_Estatus");

            entity.HasIndex(e => new { e.CveEstatus, e.Grupo }, "idx_tb_estatus_EstGpo");

            entity.Property(e => e.CveEstatus)
                .ValueGeneratedNever()
                .HasColumnName("Cve_estatus");
            entity.Property(e => e.Contrarecibo).HasColumnName("contrarecibo");
            entity.Property(e => e.CveOfiRev).HasColumnName("Cve_OfiRev");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_estatus");
            entity.Property(e => e.DescInternet)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Diario).HasColumnName("diario");
            entity.Property(e => e.OrdenCd).HasColumnName("OrdenCD");
            entity.Property(e => e.Requiereaut).HasColumnName("REQUIEREAUT");
            entity.Property(e => e.Tipo).HasColumnName("tipo");
        });

        modelBuilder.Entity<TbEstatusClienteBorrar>(entity =>
        {
            entity.HasKey(e => new { e.CveEstatus, e.CveCliente }).HasName("PK_tb_EstatusCliente");

            entity.ToTable("tb_EstatusCliente_BORRAR");

            entity.Property(e => e.CveEstatus).HasColumnName("cve_estatus");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
        });

        modelBuilder.Entity<TbEstatusTr>(entity =>
        {
            entity.HasKey(e => e.CveEstatus);

            entity.ToTable("tb_EstatusTR");

            entity.Property(e => e.CveEstatus)
                .ValueGeneratedNever()
                .HasColumnName("Cve_estatus");
            entity.Property(e => e.ACtivo).HasColumnName("aCTIVO");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("desc_estatus");
            entity.Property(e => e.Tipo).HasColumnName("tipo");
        });

        modelBuilder.Entity<TbEstatusUsu>(entity =>
        {
            entity.HasKey(e => new { e.CveEstatus, e.CveUsuario });

            entity.ToTable("tb_EstatusUsu");

            entity.Property(e => e.CveEstatus).HasColumnName("cve_estatus");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
        });

        modelBuilder.Entity<TbFoliador>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_Foliador");

            entity.Property(e => e.TCveContraRecibo).HasColumnName("tCve_ContraRecibo");
            entity.Property(e => e.TcveDetGuia).HasColumnName("TCve_DetGuia");
            entity.Property(e => e.TcveEmplHist).HasColumnName("TCve_EmplHist");
            entity.Property(e => e.TcveGuia).HasColumnName("TCve_Guia");
            entity.Property(e => e.TcveGuiaExp).HasColumnName("TCve_GuiaExp");
            entity.Property(e => e.TcveManiobra).HasColumnName("TCve_Maniobra");
            entity.Property(e => e.TcveOficina).HasColumnName("TCve_Oficina");
            entity.Property(e => e.TcveProg).HasColumnName("TCve_Prog");
        });

        modelBuilder.Entity<TbGrupoConv>(entity =>
        {
            entity.HasKey(e => e.CveGrupo);

            entity.ToTable("tb_GrupoConv");

            entity.Property(e => e.CveGrupo)
                .ValueGeneratedNever()
                .HasColumnName("cve_grupo");
            entity.Property(e => e.CveOficina).HasColumnName("CVE_OFICINA");
            entity.Property(e => e.DescGrupo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_grupo");
        });

        modelBuilder.Entity<TbGuiaAutPp>(entity =>
        {
            entity.HasKey(e => new { e.CveGuia, e.Tipo }).HasName("PK__tb_GuiaA__0D22079F471D5F8D");

            entity.ToTable("tb_GuiaAutPP");

            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
        });

        modelBuilder.Entity<TbGuiaAutSu>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_GuiaAutSUs");

            entity.HasIndex(e => e.CveGuia, "IDX_GUIA");

            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveGuiaAutSus).HasColumnName("cve_guiaAutSus");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.FechaAutoriza)
                .HasColumnType("datetime")
                .HasColumnName("fechaAutoriza");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
        });

        modelBuilder.Entity<TbGuiaCon>(entity =>
        {
            entity.HasKey(e => e.CveGuiaCon);

            entity.ToTable("tb_GuiaCon");

            entity.Property(e => e.CveGuiaCon)
                .ValueGeneratedNever()
                .HasColumnName("cve_GuiaCon");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveProd)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cve_Prod");
            entity.Property(e => e.CveUniMed)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cve_UniMed");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.ImporteIva).HasColumnName("ImporteIVA");
        });

        modelBuilder.Entity<TbGuiaConTemp>(entity =>
        {
            entity.HasKey(e => e.CveGuiaCon);

            entity.ToTable("tb_GuiaConTemp");

            entity.Property(e => e.CveGuiaCon)
                .ValueGeneratedNever()
                .HasColumnName("cve_GuiaCon");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveProd)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cve_Prod");
            entity.Property(e => e.CveUniMed)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("cve_UniMed");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.ImporteIva).HasColumnName("ImporteIVA");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
        });

        modelBuilder.Entity<TbGuiaDetalle>(entity =>
        {
            entity.HasKey(e => e.CveGuiaDet);

            entity.ToTable("tb_GuiaDetalle");

            entity.HasIndex(e => e.CveGuia, "IX_tb_GuiaDetalle_CG");

            entity.Property(e => e.CveGuiaDet)
                .ValueGeneratedNever()
                .HasColumnName("Cve_GuiaDet");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Contenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.Contenido2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CONtenido2");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveGuia).HasColumnName("Cve_Guia");
            entity.Property(e => e.CveSatProdCartaPorteSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_ProdCartaPorteSAT");
            entity.Property(e => e.CveSatUniMedSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_UniMedSAT");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.DescProdCartaPorteSat)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("desc_ProdCartaPorteSAT");
            entity.Property(e => e.Kgs).HasColumnName("kgs");
            entity.Property(e => e.MatPeligroso)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Renglon).HasColumnName("renglon");
        });

        modelBuilder.Entity<TbGuiaDetalleTemp>(entity =>
        {
            entity.HasKey(e => e.CveGuiaDet);

            entity.ToTable("tb_GuiaDetalleTemp");

            entity.HasIndex(e => e.CveGuia, "IX_tb_GuiaDetalleTemp_CG");

            entity.HasIndex(e => e.NumGuia, "IX_tb_GuiaDetalleTemp_NumGuia");

            entity.Property(e => e.CveGuiaDet)
                .ValueGeneratedNever()
                .HasColumnName("Cve_GuiaDet");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Contenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.Contenido2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CONtenido2");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveGuia).HasColumnName("Cve_Guia");
            entity.Property(e => e.CveSatProdCartaPorteSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_ProdCartaPorteSAT");
            entity.Property(e => e.CveSatUniMedSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_UniMedSAT");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.DescProdCartaPorteSat)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("desc_ProdCartaPorteSAT");
            entity.Property(e => e.Kgs).HasColumnName("kgs");
            entity.Property(e => e.MatPeligroso)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.Renglon).HasColumnName("renglon");
        });

        modelBuilder.Entity<TbGuiaEstatus>(entity =>
        {
            entity.HasKey(e => e.CveGuiaEstatus);

            entity.ToTable("tb_GuiaEstatus", tb => tb.HasTrigger("UPDATE_GUIA"));

            entity.HasIndex(e => e.TimbraPago, "IDX_TB_GUIAESTATUS_TIMPRAPAGO");

            entity.HasIndex(e => new { e.CvePagoBanco, e.CveEstatus }, "IDX_TB_GuiaEstatus_CvePagoBanco_CveEstatus");

            entity.HasIndex(e => e.Revisado, "IX_TB_GUIAESTATUS_AUDITADA");

            entity.HasIndex(e => new { e.CveGuia, e.CveEstatus, e.CveReferencia }, "IX_tb_GuiaEstatusGER");

            entity.HasIndex(e => new { e.CveEstatus, e.Referencia }, "IX_tb_GuiaEstatus_CER");

            entity.HasIndex(e => e.CveGuia, "IX_tb_GuiaEstatus_CG");

            entity.HasIndex(e => new { e.CveGuiaEstatus, e.CveEstatus }, "IX_tb_GuiaEstatus_CgeCe");

            entity.HasIndex(e => e.CveMovCon, "IX_tb_GuiaEstatus_CveMovCon");

            entity.HasIndex(e => e.CveEstatus, "IX_tb_GuiaEstatus_E");

            entity.HasIndex(e => new { e.CveEstatus, e.FechaPagoA }, "IX_tb_GuiaEstatus_EFP");

            entity.HasIndex(e => new { e.CveEstatus, e.CveUsuarioOri }, "IX_tb_GuiaEstatus_EUO");

            entity.HasIndex(e => new { e.Fecha, e.CveEstatus, e.CveUsuario }, "IX_tb_GuiaEstatus_FEU");

            entity.HasIndex(e => new { e.CveGuia, e.CveEstatus, e.CveReferencia, e.CveReferencia2 }, "IX_tb_GuiaEstatus_GERR");

            entity.HasIndex(e => new { e.CveGuia, e.Fecha, e.CveEstatus }, "IX_tb_GuiaEstatus_GFE");

            entity.HasIndex(e => new { e.CveGuia, e.CveEstatus, e.FechaComp }, "idx_tb_guiaEstatus_GEF");

            entity.HasIndex(e => e.CveContraRecibo, "idx_tb_guiaestatus_cve_contrarecibi");

            entity.Property(e => e.CveGuiaEstatus)
                .ValueGeneratedNever()
                .HasColumnName("cve_guiaEstatus");
            entity.Property(e => e.Autorizado).HasColumnName("autorizado");
            entity.Property(e => e.AvisoOcurre).HasDefaultValue(false);
            entity.Property(e => e.CuentaAlv)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CuentaALV");
            entity.Property(e => e.CuentaCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CveBanco).HasColumnName("cve_banco");
            entity.Property(e => e.CveContraRecibo).HasColumnName("Cve_ContraRecibo");
            entity.Property(e => e.CveEstatus).HasColumnName("Cve_estatus");
            entity.Property(e => e.CveGuia).HasColumnName("Cve_guia");
            entity.Property(e => e.CveMovCon).HasColumnName("cve_MovCon");
            entity.Property(e => e.CveNotaCredito).HasColumnName("cve_NotaCredito");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CvePagoBanco).HasColumnName("cve_PagoBanco");
            entity.Property(e => e.CveReferencia).HasColumnName("cve_referencia");
            entity.Property(e => e.CveReferencia2).HasColumnName("cve_referencia2");
            entity.Property(e => e.CveReferencia3).HasColumnName("CVE_REFERENCIA3");
            entity.Property(e => e.CveUsuario).HasColumnName("Cve_usuario");
            entity.Property(e => e.CveUsuarioConf).HasColumnName("Cve_UsuarioConf");
            entity.Property(e => e.CveUsuarioOri).HasColumnName("Cve_UsuarioOri");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("Desc_estatus");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion2)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion2");
            entity.Property(e => e.Descuento).HasColumnName("descuento");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaComp).HasColumnType("datetime");
            entity.Property(e => e.FechaPagoA).HasColumnType("datetime");
            entity.Property(e => e.NomBanco)
                .HasMaxLength(40)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("nom_banco");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_usuario");
            entity.Property(e => e.Notas)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NumNotaCaCr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_notaCaCr");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.RefePagoA)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Referencia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("referencia");
            entity.Property(e => e.Referencia2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("referencia2");
            entity.Property(e => e.Revisado).HasColumnName("revisado");
            entity.Property(e => e.SaldoGuia).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Verificado).HasColumnName("VERIFICADO");
        });

        modelBuilder.Entity<TbGuiaExp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_GuiaExp");

            entity.Property(e => e.ActualizaObs).HasColumnName("actualizaObs");
            entity.Property(e => e.ApeMatD)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApeMatP)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApeMatR)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApePatD)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApePatP)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApePatR)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Caja).HasColumnName("caja");
            entity.Property(e => e.Cantidad1).HasColumnName("cantidad1");
            entity.Property(e => e.Cantidad2).HasColumnName("cantidad2");
            entity.Property(e => e.Cantidad3).HasColumnName("cantidad3");
            entity.Property(e => e.Cantidad4).HasColumnName("cantidad4");
            entity.Property(e => e.CiudadDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadDes");
            entity.Property(e => e.CiudadPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadPaga");
            entity.Property(e => e.CiudadRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadRem");
            entity.Property(e => e.ColoniaDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaDes");
            entity.Property(e => e.ColoniaPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaPaga");
            entity.Property(e => e.ColoniaRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaRem");
            entity.Property(e => e.Comanda)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("comanda");
            entity.Property(e => e.Contenido1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("contenido1");
            entity.Property(e => e.Contenido2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("contenido2");
            entity.Property(e => e.Contenido3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("contenido3");
            entity.Property(e => e.Contenido4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("contenido4");
            entity.Property(e => e.CveCamion).HasColumnName("cve_camion");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_ciudadDes");
            entity.Property(e => e.CveCiudadPaga).HasColumnName("cve_ciudadPaga");
            entity.Property(e => e.CveCiudadRem).HasColumnName("cve_ciudadRem");
            entity.Property(e => e.CveClienteDes).HasColumnName("cve_ClienteDes");
            entity.Property(e => e.CveClientePaga).HasColumnName("cve_ClientePaga");
            entity.Property(e => e.CveClienteRem).HasColumnName("cve_ClienteRem");
            entity.Property(e => e.CveCobrador).HasColumnName("cve_cobrador");
            entity.Property(e => e.CveEmpRecibe).HasColumnName("cve_empRecibe");
            entity.Property(e => e.CveEmpRecolecta).HasColumnName("cve_empRecolecta");
            entity.Property(e => e.CveEmpaque1).HasColumnName("cve_empaque1");
            entity.Property(e => e.CveEmpaque2).HasColumnName("cve_empaque2");
            entity.Property(e => e.CveEmpaque3).HasColumnName("cve_empaque3");
            entity.Property(e => e.CveEmpaque4).HasColumnName("cve_empaque4");
            entity.Property(e => e.CveEstadoDes).HasColumnName("cve_estadoDes");
            entity.Property(e => e.CveEstadoPaga).HasColumnName("cve_estadoPaga");
            entity.Property(e => e.CveEstadoRem).HasColumnName("cve_estadoRem");
            entity.Property(e => e.CveEstatus).HasColumnName("cve_estatus");
            entity.Property(e => e.CveEstibador).HasColumnName("cve_estibador");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveGuiaEstatus).HasColumnName("cve_GuiaEstatus");
            entity.Property(e => e.CveGuiaEstatusRev).HasColumnName("Cve_GuiaEstatusRev");
            entity.Property(e => e.CveGuiaEstatusViaje).HasColumnName("cve_GuiaEstatusViaje");
            entity.Property(e => e.CveGuiaExp).HasColumnName("cve_guiaExp");
            entity.Property(e => e.CveLiquidacion).HasColumnName("cve_liquidacion");
            entity.Property(e => e.CveManiobra).HasColumnName("cve_maniobra");
            entity.Property(e => e.CveMaterial).HasColumnName("cve_Material");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveOfiDes).HasColumnName("cve_ofiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveOperador).HasColumnName("cve_operador");
            entity.Property(e => e.CveRemision).HasColumnName("cve_remision");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.DescCamion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_camion");
            entity.Property(e => e.DescEmpaque1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque1");
            entity.Property(e => e.DescEmpaque2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque2");
            entity.Property(e => e.DescEmpaque3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque3");
            entity.Property(e => e.DescEmpaque4)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_empaque4");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("Desc_estatus");
            entity.Property(e => e.DescMaterial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_material");
            entity.Property(e => e.DescOfiDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiDes");
            entity.Property(e => e.DescOfiOri)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiOri");
            entity.Property(e => e.DireccionDes)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionDes");
            entity.Property(e => e.DireccionPaga)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionPaga");
            entity.Property(e => e.DireccionRem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionRem");
            entity.Property(e => e.EmailDes)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailRem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Entrega).HasColumnName("entrega");
            entity.Property(e => e.EntregarEn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EstadoDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoDes");
            entity.Property(e => e.EstadoPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoPaga");
            entity.Property(e => e.EstadoRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoRem");
            entity.Property(e => e.Estante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estante");
            entity.Property(e => e.ExisteD).HasColumnName("existeD");
            entity.Property(e => e.ExisteP).HasColumnName("existeP");
            entity.Property(e => e.ExisteR).HasColumnName("existeR");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaMan).HasColumnType("datetime");
            entity.Property(e => e.Fechaentrega)
                .HasColumnType("datetime")
                .HasColumnName("FECHAENTREGA");
            entity.Property(e => e.FolioInternet)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.Kgs1).HasColumnName("kgs1");
            entity.Property(e => e.Kgs2).HasColumnName("kgs2");
            entity.Property(e => e.Kgs3).HasColumnName("kgs3");
            entity.Property(e => e.Kgs4).HasColumnName("kgs4");
            entity.Property(e => e.Kms).HasColumnName("kms");
            entity.Property(e => e.Maniobras).HasColumnName("maniobras");
            entity.Property(e => e.NomCobrador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_cobrador");
            entity.Property(e => e.NomCteD)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NomCteP)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NomCteR)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NomEmpRecibe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_empRecibe");
            entity.Property(e => e.NomEmpRecolecta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_EmpRecolecta");
            entity.Property(e => e.NomOperador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_operador");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NombreDes)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreDes");
            entity.Property(e => e.NombrePaga)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombrePaga");
            entity.Property(e => e.NombreRem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreRem");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.ObserMan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.Poliza)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("poliza");
            entity.Property(e => e.PreGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("preGuia");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo");
            entity.Property(e => e.RecogerEn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("recogerEn");
            entity.Property(e => e.Recoleccion).HasColumnName("recoleccion");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcDes)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcDes");
            entity.Property(e => e.RfcPaga)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcPaga");
            entity.Property(e => e.RfcRem)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcRem");
            entity.Property(e => e.TelDes)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("telDes");
            entity.Property(e => e.TelPaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telPaga");
            entity.Property(e => e.TelRem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telRem");
            entity.Property(e => e.Tipocambio).HasColumnName("tipocambio");
            entity.Property(e => e.Total).HasColumnName("total");
        });

        modelBuilder.Entity<TbGuiaFtoNum>(entity =>
        {
            entity.HasKey(e => e.CveGuia).HasName("PK_tb_NotaCaCr_FtoNum");

            entity.ToTable("tb_Guia_FtoNum");

            entity.HasIndex(e => e.NumGuia, "IX_tb_NotaCaCr_FtoNum");

            entity.Property(e => e.CveGuia)
                .ValueGeneratedNever()
                .HasColumnName("cve_Guia");
            entity.Property(e => e.CadenaOriginal)
                .HasMaxLength(2000)
                .HasColumnName("cadenaOriginal");
            entity.Property(e => e.CadenaOriginalNew)
                .HasMaxLength(2000)
                .HasColumnName("cadenaOriginalNEW");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_Guia");
            entity.Property(e => e.Sello).HasMaxLength(1000);
            entity.Property(e => e.SelloNew).HasMaxLength(1000);
        });

        modelBuilder.Entity<TbGuiaGuium>(entity =>
        {
            entity.HasKey(e => new { e.CveGuia, e.CveGuia2 });

            entity.ToTable("tb_GuiaGuia");

            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveGuia2).HasColumnName("cve_guia2");
            entity.Property(e => e.NumGuia2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia2");
        });

        modelBuilder.Entity<TbGuiaInventario>(entity =>
        {
            entity.HasKey(e => new { e.CveGuia, e.FechaInv }).HasName("PK_tb_GuiaInvetario");

            entity.ToTable("tb_GuiaInventario");

            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.FechaInv)
                .HasColumnType("datetime")
                .HasColumnName("fechaInv");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveUsuario).HasColumnName("CVE_USUARIO");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOM_USUARIO");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("observaciones");
        });

        modelBuilder.Entity<TbGuiaPago>(entity =>
        {
            entity.HasKey(e => e.CveGuia);

            entity.ToTable("tb_GuiaPago");

            entity.Property(e => e.CveGuia)
                .ValueGeneratedNever()
                .HasColumnName("cve_guia");
            entity.Property(e => e.CuentaChq)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CveBanco).HasColumnName("cve_banco");
            entity.Property(e => e.NomBanco)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("nom_banco");
            entity.Property(e => e.Referencia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("referencia");
        });

        modelBuilder.Entity<TbGuiaPp>(entity =>
        {
            entity.HasKey(e => e.CveGuia);

            entity.ToTable("tb_GuiaPP");

            entity.HasIndex(e => e.CveGuiaPp, "IX_tb_GuiaPP");

            entity.HasIndex(e => e.NumGuia, "IX_tb_GuiaPP_1");

            entity.Property(e => e.CveGuia)
                .ValueGeneratedNever()
                .HasColumnName("cve_Guia");
            entity.Property(e => e.ConsecPp).HasColumnName("ConsecPP");
            entity.Property(e => e.CveGuiaPp).HasColumnName("cve_GuiaPP");
            entity.Property(e => e.Entrega).HasColumnName("entrega");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_Guia");
            entity.Property(e => e.NumGuiaPp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_GuiaPP");
            entity.Property(e => e.Recoleccion).HasColumnName("recoleccion");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.Usada).HasColumnName("usada");
        });

        modelBuilder.Entity<TbGuiaSu>(entity =>
        {
            entity.HasKey(e => new { e.CveGuiaCan, e.CveGuiaSus });

            entity.ToTable("tb_GuiaSUS");

            entity.HasIndex(e => new { e.CveGuiaCan, e.NumGuiaSus }, "IDX_tb_GuiaSus_CveGuiaCan_NumGuiaSus");

            entity.HasIndex(e => new { e.CveGuiaSus, e.OtroMes }, "IX_TB_GUIASUS_CveGuiaSus_OtroMes");

            entity.HasIndex(e => e.NumGuiaCan, "IX_tb_GuiaSUS");

            entity.HasIndex(e => e.NumGuiaSus, "IX_tb_GuiaSUS_1");

            entity.Property(e => e.CveGuiaCan).HasColumnName("cve_guiaCAN");
            entity.Property(e => e.CveGuiaSus).HasColumnName("cve_guiaSUS");
            entity.Property(e => e.Auditado).HasColumnName("AUDITADO");
            entity.Property(e => e.CveGuiaestatus).HasColumnName("cve_guiaestatus");
            entity.Property(e => e.CveUsuAudita).HasColumnName("cve_UsuAudita");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_Usuario");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaAudita).HasColumnName("fecha_Audita");
            entity.Property(e => e.FechaCaptura).HasColumnType("datetime");
            entity.Property(e => e.FechaRevisa).HasColumnName("fecha_REVISA");
            entity.Property(e => e.NomUsuAudita)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_UsuAudita");
            entity.Property(e => e.NomUsuRevisa)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_UsuREVISA");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_Usuario");
            entity.Property(e => e.NumGuiaCan)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guiaCAN");
            entity.Property(e => e.NumGuiaSus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("num_guiaSUS");
        });

        modelBuilder.Entity<TbGuiaTemp>(entity =>
        {
            entity.HasKey(e => e.CveGuia);

            entity.ToTable("tb_GuiaTemp");

            entity.HasIndex(e => e.NumGuia, "IX_tb_GuiaTemp_NG");

            entity.Property(e => e.CveGuia)
                .ValueGeneratedNever()
                .HasColumnName("Cve_Guia");
            entity.Property(e => e.ActualizaObs).HasColumnName("actualizaObs");
            entity.Property(e => e.AseguradoraCamion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CadenaOriginal).HasMaxLength(2000);
            entity.Property(e => e.Caja).HasColumnName("caja");
            entity.Property(e => e.CalleDes)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Cita).HasColumnName("cita");
            entity.Property(e => e.CiudadDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadDes");
            entity.Property(e => e.CiudadEmi)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CiudadPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadPaga");
            entity.Property(e => e.CiudadRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadRem");
            entity.Property(e => e.CodZona)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ColoniaDes)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("coloniaDes");
            entity.Property(e => e.ColoniaPaga)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("coloniaPaga");
            entity.Property(e => e.ColoniaRem)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("coloniaRem");
            entity.Property(e => e.ColoniaSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("coloniaSatDes");
            entity.Property(e => e.ColoniaSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("coloniaSatOri");
            entity.Property(e => e.Coloniaemi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("COLONIAemi");
            entity.Property(e => e.Comanda)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("comanda");
            entity.Property(e => e.ConsecPp).HasColumnName("ConsecPP");
            entity.Property(e => e.CpDes)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CpRem)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Cpac).HasColumnName("CPAC");
            entity.Property(e => e.Cpemi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPemi");
            entity.Property(e => e.Cppaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPPaga");
            entity.Property(e => e.CveCamion).HasColumnName("cve_camion");
            entity.Property(e => e.CveCamionRecol).HasColumnName("cve_camionRecol");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_ciudadDes");
            entity.Property(e => e.CveCiudadPaga).HasColumnName("cve_ciudadPaga");
            entity.Property(e => e.CveCiudadRem).HasColumnName("cve_ciudadRem");
            entity.Property(e => e.CveClienteDes).HasColumnName("cve_ClienteDes");
            entity.Property(e => e.CveClientePaga).HasColumnName("cve_ClientePaga");
            entity.Property(e => e.CveClienteRem).HasColumnName("cve_ClienteRem");
            entity.Property(e => e.CveCobrador).HasColumnName("cve_cobrador");
            entity.Property(e => e.CveDestOcurre).HasColumnName("cve_DestOcurre");
            entity.Property(e => e.CveEmpRecibe).HasColumnName("cve_empRecibe");
            entity.Property(e => e.CveEmpRecolecta).HasColumnName("cve_empRecolecta");
            entity.Property(e => e.CveEstadoDes).HasColumnName("cve_estadoDes");
            entity.Property(e => e.CveEstadoPaga).HasColumnName("cve_estadoPaga");
            entity.Property(e => e.CveEstadoRem).HasColumnName("cve_estadoRem");
            entity.Property(e => e.CveEstatus).HasColumnName("CVE_ESTATUS");
            entity.Property(e => e.CveEstibador).HasColumnName("cve_estibador");
            entity.Property(e => e.CveGuiaEstatus).HasColumnName("cve_GuiaEstatus");
            entity.Property(e => e.CveGuiaEstatusRev).HasColumnName("Cve_GuiaEstatusRev");
            entity.Property(e => e.CveGuiaEstatusViaje).HasColumnName("cve_GuiaEstatusViaje");
            entity.Property(e => e.CveGuiaOri).HasColumnName("cve_GuiaOri");
            entity.Property(e => e.CveGuiasus).HasColumnName("CVE_GUIASUS");
            entity.Property(e => e.CveLiquidacion).HasColumnName("cve_liquidacion");
            entity.Property(e => e.CveManiobra).HasColumnName("cve_maniobra");
            entity.Property(e => e.CveMaterial).HasColumnName("cve_Material");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveOfiDes).HasColumnName("cve_ofiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveOperador).HasColumnName("cve_operador");
            entity.Property(e => e.CveRemision).HasColumnName("cve_remision");
            entity.Property(e => e.CveSatRegimenFiscalPaga)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cveSAT_RegimenFiscalPaga");
            entity.Property(e => e.CveSatUniMedCcpsat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_UniMedCCPSAT");
            entity.Property(e => e.CveSupervisor).HasColumnName("cve_supervisor");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.DescCamion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_camion");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("DESC_ESTATUS");
            entity.Property(e => e.DescMaterial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_material");
            entity.Property(e => e.DescOfiDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiDes");
            entity.Property(e => e.DescOfiOri)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiOri");
            entity.Property(e => e.DireccionDes)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("direccionDes");
            entity.Property(e => e.DireccionEmi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccionEMI");
            entity.Property(e => e.DireccionPaga)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccionPaga");
            entity.Property(e => e.DireccionRem)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccionRem");
            entity.Property(e => e.EmailDes)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailRem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Entrega).HasColumnName("entrega");
            entity.Property(e => e.EntregarEn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EstadoDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoDes");
            entity.Property(e => e.EstadoEmi)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoEmi");
            entity.Property(e => e.EstadoPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoPaga");
            entity.Property(e => e.EstadoRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoRem");
            entity.Property(e => e.EstadoSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("estadoSatDes");
            entity.Property(e => e.EstadoSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("estadoSatOri");
            entity.Property(e => e.Estante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estante");
            entity.Property(e => e.Estibable).HasColumnName("estibable");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaMan).HasColumnType("datetime");
            entity.Property(e => e.FechaMarcaMan).HasColumnType("datetime");
            entity.Property(e => e.Fechaentrega)
                .HasColumnType("datetime")
                .HasColumnName("FECHAENTREGA");
            entity.Property(e => e.FolioInternet)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.FormaPagoCo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FormaPagoCO");
            entity.Property(e => e.Incobrable).HasColumnName("INCOBRABLE");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.Kms).HasColumnName("kms");
            entity.Property(e => e.LicenciaOper)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.LocalidadSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("localidadSatDes");
            entity.Property(e => e.LocalidadSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("localidadSatOri");
            entity.Property(e => e.Maniobras).HasColumnName("maniobras");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.ModeloCamion)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.MotivoCancela).HasColumnName("motivoCancela");
            entity.Property(e => e.MunicipioSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("municipioSatDes");
            entity.Property(e => e.MunicipioSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("municipioSatOri");
            entity.Property(e => e.NomCobrador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_cobrador");
            entity.Property(e => e.NomEmpRecibe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_empRecibe");
            entity.Property(e => e.NomEmpRecolecta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_EmpRecolecta");
            entity.Property(e => e.NomOperador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_operador");
            entity.Property(e => e.NomSupervisor)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_supervisor");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NombreDes)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombreDes");
            entity.Property(e => e.NombreOper)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.NombrePaga)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombrePaga");
            entity.Property(e => e.NombreRem)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombreRem");
            entity.Property(e => e.NumExtPaga)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.NumGuiaOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_GuiaOri");
            entity.Property(e => e.NumIntPaga)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumPreGuia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Numextemi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXTemi");
            entity.Property(e => e.Numintemi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINTemi");
            entity.Property(e => e.ObserMan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.PlacaCaja)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.PlacaCamion)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Poliza)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("poliza");
            entity.Property(e => e.PolizaCamion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PreGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("preGuia");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo");
            entity.Property(e => e.RecogerEn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("recogerEn");
            entity.Property(e => e.Recoleccion).HasColumnName("recoleccion");
            entity.Property(e => e.RelPp).HasColumnName("RelPP");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcDes)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcDes");
            entity.Property(e => e.RfcOper)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.RfcPaga)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcPaga");
            entity.Property(e => e.RfcRem)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcRem");
            entity.Property(e => e.SaldoPp).HasColumnName("SaldoPP");
            entity.Property(e => e.Sello).HasMaxLength(1000);
            entity.Property(e => e.TelDes)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("telDes");
            entity.Property(e => e.TelPaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telPaga");
            entity.Property(e => e.TelRem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telRem");
            entity.Property(e => e.TipoCajaSat)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TipoCamionSat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TipoCamionSAT");
            entity.Property(e => e.Tipocambio).HasColumnName("tipocambio");
            entity.Property(e => e.Total).HasColumnName("total");
            entity.Property(e => e.UniMedCo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UniMedCO");
            entity.Property(e => e.UsoCfdi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("UsoCFDI");
        });

        modelBuilder.Entity<TbGuiaTimbre>(entity =>
        {
            entity.HasKey(e => e.CveGuia);

            entity.ToTable("tb_GuiaTimbre");

            entity.HasIndex(e => e.EstatusCancela, "IDX_TB_GUIATIMBRE_ESTATUSCANCELA");

            entity.HasIndex(e => e.NumGuia, "idx_tb_GuiaTimbre_numguia");

            entity.HasIndex(e => e.Uuid, "idx_tb_guiaTimbre_uuid");

            entity.Property(e => e.CveGuia)
                .ValueGeneratedNever()
                .HasColumnName("cve_guia");
            entity.Property(e => e.AcuseCancela).IsUnicode(false);
            entity.Property(e => e.CadenaOriTfd)
                .HasColumnType("text")
                .HasColumnName("cadenaOriTFD");
            entity.Property(e => e.Certificado)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CertificadoSat)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CertificadoSAT");
            entity.Property(e => e.DescEstatusCancela)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("desc_EstatusCancela");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaTimbre).HasColumnType("datetime");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.Pdf).HasColumnName("PDF");
            entity.Property(e => e.QrCode).HasColumnType("image");
            entity.Property(e => e.SelloCfdi)
                .IsUnicode(false)
                .HasColumnName("selloCfdi");
            entity.Property(e => e.SelloSat)
                .HasMaxLength(1000)
                .HasColumnName("SelloSAT");
            entity.Property(e => e.Tfd)
                .IsUnicode(false)
                .HasColumnName("tfd");
            entity.Property(e => e.Uuid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UUID");
            entity.Property(e => e.Xml)
                .IsUnicode(false)
                .HasColumnName("xml");
            entity.Property(e => e.XmlOri).IsUnicode(false);
            entity.Property(e => e.Xmlcancela)
                .IsUnicode(false)
                .HasColumnName("xmlcancela");
        });

        modelBuilder.Entity<TbGuiasLdiario>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_GuiasLDiario");

            entity.Property(e => e.Anio).HasColumnName("anio");
            entity.Property(e => e.Mes).HasColumnName("mes");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guia");
        });

        modelBuilder.Entity<TbGuia>(entity =>
        {
            entity.HasKey(e => e.CveGuia);

            entity.ToTable("tb_Guia");

            entity.HasIndex(e => new { e.FechaAlta, e.Activa, e.Saldo }, "IDX_TB_GUIAFecSdoAct");

            entity.HasIndex(e => new { e.NumGuia, e.CveEmpresa }, "IDX_TB_GUIA_NumGuiCveEmp");

            entity.HasIndex(e => e.CveValija, "IX_TB_GUIA_CVE_VALIJA");

            entity.HasIndex(e => e.CodigoRastreo, "IX_Tb_guia_codigoRastreo");

            entity.HasIndex(e => new { e.CveClientePaga, e.TipoCarga }, "IX_tb_Guia_CtepTC");

            entity.HasIndex(e => new { e.CveClientePaga, e.FechaAlta, e.CondPago }, "IX_tb_Guia_FCC");

            entity.HasIndex(e => new { e.FechaAlta, e.Archivo, e.TipoCarga, e.CveEstatus }, "IX_tb_Guia_FCE");

            entity.HasIndex(e => new { e.FechaAlta, e.TipoCarga, e.CveCiudadDes, e.CveEstatus }, "IX_tb_Guia_FTDE");

            entity.HasIndex(e => e.FechaCancela, "IX_tb_Guia_FecCan");

            entity.HasIndex(e => e.NumGuia, "IX_tb_Guia_NG");

            entity.HasIndex(e => new { e.CveOfiOri, e.CveCiudadDes, e.FechaAlta }, "IX_tb_Guia_ODF");

            entity.HasIndex(e => new { e.Prefijo, e.Consec }, "IX_tb_Guia_PC");

            entity.HasIndex(e => new { e.Prefijo, e.FechaAlta }, "IX_tb_Guia_PF");

            entity.HasIndex(e => new { e.RfcRem, e.RfcDes, e.RfcPaga }, "IX_tb_Guia_RFC");

            entity.HasIndex(e => new { e.CveRemision, e.CveOfiOri, e.FechaAlta }, "IX_tb_Guia_Rem");

            entity.HasIndex(e => new { e.CveGuiaEstatus, e.CveClientePaga }, "IX_tb_guia_CGE_CCP");

            entity.HasIndex(e => e.CveZona, "IX_tb_guia_cve_zona");

            entity.HasIndex(e => e.CveGuiaEstatus, "idx_tb_Guia_CveGE");

            entity.HasIndex(e => new { e.CveClienteRem, e.CveClienteDes }, "idx_tb_guia_RemDes");

            entity.HasIndex(e => e.CveLiquidacion, "idx_tb_guia_cveliq");

            entity.HasIndex(e => e.Prepago, "ix_tb_Guia_Prepago");

            entity.HasIndex(e => e.RelPp, "ix_tb_Guia_RelPP");

            entity.Property(e => e.CveGuia)
                .ValueGeneratedNever()
                .HasColumnName("Cve_Guia");
            entity.Property(e => e.ActualizaObs).HasColumnName("actualizaObs");
            entity.Property(e => e.AseguradoraCamion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BancoPago)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.CadenaOriginal).HasMaxLength(2000);
            entity.Property(e => e.Caja).HasColumnName("caja");
            entity.Property(e => e.CalleDes)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.CargoOcurre).HasDefaultValue(false);
            entity.Property(e => e.Causacancela).HasColumnName("CAUSACANCELA");
            entity.Property(e => e.Cita).HasColumnName("cita");
            entity.Property(e => e.CiudadDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadDes");
            entity.Property(e => e.CiudadEmi)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CiudadPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadPaga");
            entity.Property(e => e.CiudadRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadRem");
            entity.Property(e => e.CodRastreoCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CodZona)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.CodigoRastreo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ColoniaDes)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("coloniaDes");
            entity.Property(e => e.ColoniaPaga)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("coloniaPaga");
            entity.Property(e => e.ColoniaRem)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("coloniaRem");
            entity.Property(e => e.ColoniaSatDes)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("coloniaSatDes");
            entity.Property(e => e.ColoniaSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("coloniaSatOri");
            entity.Property(e => e.Coloniaemi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("COLONIAemi");
            entity.Property(e => e.Comanda)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("comanda");
            entity.Property(e => e.ConsecPp).HasColumnName("ConsecPP");
            entity.Property(e => e.CpDes)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CpRem)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Cpac).HasColumnName("CPAC");
            entity.Property(e => e.Cpemi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPemi");
            entity.Property(e => e.Cppaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPPaga");
            entity.Property(e => e.CuentaPago)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CveAgeVta).HasColumnName("cve_AgeVta");
            entity.Property(e => e.CveAnotacion).HasColumnName("cve_anotacion");
            entity.Property(e => e.CveCamion).HasColumnName("cve_camion");
            entity.Property(e => e.CveCamionRecol).HasColumnName("cve_camionRecol");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_ciudadDes");
            entity.Property(e => e.CveCiudadPaga).HasColumnName("cve_ciudadPaga");
            entity.Property(e => e.CveCiudadRem).HasColumnName("cve_ciudadRem");
            entity.Property(e => e.CveClienteDes).HasColumnName("cve_ClienteDes");
            entity.Property(e => e.CveClientePaga).HasColumnName("cve_ClientePaga");
            entity.Property(e => e.CveClienteRem).HasColumnName("cve_ClienteRem");
            entity.Property(e => e.CveCobrador).HasColumnName("cve_cobrador");
            entity.Property(e => e.CveDestOcurre).HasColumnName("cve_DestOcurre");
            entity.Property(e => e.CveEmpRecibe).HasColumnName("cve_empRecibe");
            entity.Property(e => e.CveEmpRecolecta).HasColumnName("cve_empRecolecta");
            entity.Property(e => e.CveEmpresa).HasColumnName("cve_empresa");
            entity.Property(e => e.CveEstadoDes).HasColumnName("cve_estadoDes");
            entity.Property(e => e.CveEstadoPaga).HasColumnName("cve_estadoPaga");
            entity.Property(e => e.CveEstadoRem).HasColumnName("cve_estadoRem");
            entity.Property(e => e.CveEstatus).HasColumnName("CVE_ESTATUS");
            entity.Property(e => e.CveEstibador).HasColumnName("cve_estibador");
            entity.Property(e => e.CveGuiaEstatus).HasColumnName("cve_GuiaEstatus");
            entity.Property(e => e.CveGuiaEstatusRev).HasColumnName("Cve_GuiaEstatusRev");
            entity.Property(e => e.CveGuiaEstatusViaje).HasColumnName("cve_GuiaEstatusViaje");
            entity.Property(e => e.CveGuiasus).HasColumnName("CVE_GUIASUS");
            entity.Property(e => e.CveLiquidacion).HasColumnName("cve_liquidacion");
            entity.Property(e => e.CveManiobra).HasColumnName("cve_maniobra");
            entity.Property(e => e.CveMaterial).HasColumnName("cve_Material");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveOfiDes).HasColumnName("cve_ofiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveOperador).HasColumnName("cve_operador");
            entity.Property(e => e.CveRemision).HasColumnName("cve_remision");
            entity.Property(e => e.CveSatRegimenFiscalPaga)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cveSAT_RegimenFiscalPaga");
            entity.Property(e => e.CveSatUniMedCcpsat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_UniMedCCPSAT");
            entity.Property(e => e.CveSupervisor).HasColumnName("cve_supervisor");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.CveValija).HasColumnName("CVE_VALIJA");
            entity.Property(e => e.CveZona).HasColumnName("CVE_ZONA");
            entity.Property(e => e.DescCamion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_camion");
            entity.Property(e => e.DescDocsAnexos)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("DESC_ESTATUS");
            entity.Property(e => e.DescMaterial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_material");
            entity.Property(e => e.DescOfiDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiDes");
            entity.Property(e => e.DescOfiOri)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiOri");
            entity.Property(e => e.DireccionDes)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("direccionDes");
            entity.Property(e => e.DireccionEmi)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccionEMI");
            entity.Property(e => e.DireccionPaga)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccionPaga");
            entity.Property(e => e.DireccionRem)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccionRem");
            entity.Property(e => e.EmailDes)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailRem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Entrega).HasColumnName("entrega");
            entity.Property(e => e.EntregarEn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EstadoDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoDes");
            entity.Property(e => e.EstadoEmi)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoEmi");
            entity.Property(e => e.EstadoPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoPaga");
            entity.Property(e => e.EstadoRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoRem");
            entity.Property(e => e.EstadoSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("estadoSatDes");
            entity.Property(e => e.EstadoSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("estadoSatOri");
            entity.Property(e => e.Estante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estante");
            entity.Property(e => e.Estibable).HasColumnName("estibable");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaCita).HasColumnType("datetime");
            entity.Property(e => e.FechaMan).HasColumnType("datetime");
            entity.Property(e => e.FechaMarcaMan).HasColumnType("datetime");
            entity.Property(e => e.Fechaentrega)
                .HasColumnType("datetime")
                .HasColumnName("FECHAENTREGA");
            entity.Property(e => e.FolioId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FolioID");
            entity.Property(e => e.FolioInternet)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.FormaPagoCo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FormaPagoCO");
            entity.Property(e => e.HoraEnt)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IdCcp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IdCCP");
            entity.Property(e => e.Incobrable).HasColumnName("INCOBRABLE");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.Kms).HasColumnName("kms");
            entity.Property(e => e.LicenciaOper)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.LocalidadSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("localidadSatDes");
            entity.Property(e => e.LocalidadSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("localidadSatOri");
            entity.Property(e => e.Maniobras).HasColumnName("maniobras");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.ModeloCamion)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.MotivoCancela).HasColumnName("motivoCancela");
            entity.Property(e => e.MotivoCancelaSat)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.MunicipioSatDes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("municipioSatDes");
            entity.Property(e => e.MunicipioSatOri)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("municipioSatOri");
            entity.Property(e => e.NomCobrador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_cobrador");
            entity.Property(e => e.NomEmpRecibe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_empRecibe");
            entity.Property(e => e.NomEmpRecolecta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_EmpRecolecta");
            entity.Property(e => e.NomOperador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_operador");
            entity.Property(e => e.NomSupervisor)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_supervisor");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NombreDes)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombreDes");
            entity.Property(e => e.NombreOper)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.NombrePaga)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombrePaga");
            entity.Property(e => e.NombreRem)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombreRem");
            entity.Property(e => e.NumExtPaga)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumFacCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.NumIntPaga)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumPreGuia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Numextemi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXTemi");
            entity.Property(e => e.Numintemi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINTemi");
            entity.Property(e => e.ObserMan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.PlacaCaja)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.PlacaCamion)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Poliza)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("poliza");
            entity.Property(e => e.PolizaCamion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PreGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("preGuia");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo");
            entity.Property(e => e.Problema).HasColumnName("PROBLEMA");
            entity.Property(e => e.RecibeEnt)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RecogerEn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("recogerEn");
            entity.Property(e => e.Recoleccion).HasColumnName("recoleccion");
            entity.Property(e => e.RelPp).HasColumnName("RelPP");
            entity.Property(e => e.RespProdQuim)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcDes)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcDes");
            entity.Property(e => e.RfcOper)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.RfcPaga)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcPaga");
            entity.Property(e => e.RfcRem)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcRem");
            entity.Property(e => e.SaldoPp).HasColumnName("SaldoPP");
            entity.Property(e => e.Sello).HasMaxLength(1000);
            entity.Property(e => e.TelDes)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("telDes");
            entity.Property(e => e.TelPaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telPaga");
            entity.Property(e => e.TelRem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telRem");
            entity.Property(e => e.TipoCajaSat)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TipoCamionSat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TipoCamionSAT");
            entity.Property(e => e.TipoId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("TipoID");
            entity.Property(e => e.Tipocambio).HasColumnName("tipocambio");
            entity.Property(e => e.Total).HasColumnName("total");
            entity.Property(e => e.UniMedCo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UniMedCO");
            entity.Property(e => e.UsoCfdi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("UsoCFDI");
            entity.Property(e => e.UsuAuditaCan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UsuEnt)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Uuidsustituye)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UUIDSustituye");
            entity.Property(e => e.VersionCfdi)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("versionCFDI");
            entity.Property(e => e.XmlCfd)
                .IsUnicode(false)
                .HasColumnName("xmlCFD");
        });

        modelBuilder.Entity<TbHorarioVerano>(entity =>
        {
            entity.HasKey(e => new { e.FechaIni, e.FechaFin });

            entity.ToTable("tb_HorarioVerano");
        });

        modelBuilder.Entity<TbIva>(entity =>
        {
            entity.HasKey(e => new { e.FechaIni, e.FechaFin });

            entity.ToTable("tb_IVA");

            entity.Property(e => e.FechaIni)
                .HasColumnType("datetime")
                .HasColumnName("fechaIni");
            entity.Property(e => e.FechaFin)
                .HasColumnType("datetime")
                .HasColumnName("fechaFin");
            entity.Property(e => e.PorcIva).HasColumnName("PorcIVA");
        });

        modelBuilder.Entity<TbKmsEntrega>(entity =>
        {
            entity.HasKey(e => new { e.CveOficinaOri, e.CveCiudadDes });

            entity.ToTable("tb_KmsEntrega");

            entity.Property(e => e.CveOficinaOri).HasColumnName("cve_oficinaOri");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_CiudadDes");
        });

        modelBuilder.Entity<TbMantenimiento>(entity =>
        {
            entity.HasKey(e => e.CveMantenimiento);

            entity.ToTable("tb_Mantenimiento");

            entity.Property(e => e.CveMantenimiento)
                .ValueGeneratedNever()
                .HasColumnName("cve_Mantenimiento");
            entity.Property(e => e.CveCamion).HasColumnName("cve_Camion");
            entity.Property(e => e.CvePaquete).HasColumnName("cve_Paquete");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Kms).HasColumnName("kms");
            entity.Property(e => e.NumOrden)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Tipo).HasColumnName("TIPO");
        });

        modelBuilder.Entity<TbMaterial>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_Material");

            entity.Property(e => e.CveMaterial).HasColumnName("Cve_material");
            entity.Property(e => e.DescMaterial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_material");
        });

        modelBuilder.Entity<TbMe>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_mes");

            entity.Property(e => e.Mes).HasColumnName("mes");
            entity.Property(e => e.Nombre)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TbMonedum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_moneda");

            entity.Property(e => e.CveMoneda).HasColumnName("Cve_moneda");
            entity.Property(e => e.DescMoneda)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_moneda");
            entity.Property(e => e.Idioma)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("idioma");
            entity.Property(e => e.LeyendaPlural)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.LeyendaSingular)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Simbolo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("simbolo");
            entity.Property(e => e.Terminacion)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("terminacion");
        });

        modelBuilder.Entity<TbMotivoCancela>(entity =>
        {
            entity.HasKey(e => e.CveMotivo);

            entity.ToTable("tb_MotivoCancela");

            entity.Property(e => e.CveMotivo)
                .ValueGeneratedNever()
                .HasColumnName("cve_motivo");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.DescMotivo)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("desc_motivo");
        });

        modelBuilder.Entity<TbMovsContaIn>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_MovsContaIN");

            entity.HasIndex(e => e.CveGuiaestatusPa, "IX_tb_MovsContaIN");

            entity.HasIndex(e => e.CveGuiaestatusCo, "IX_tb_MovsContaIN_1");

            entity.HasIndex(e => e.CveGuiaestatusCa, "IX_tb_MovsContaIN_2");

            entity.HasIndex(e => e.Tipo, "IX_tb_MovsContaIN_3");

            entity.HasIndex(e => new { e.CveBanco, e.Fecha, e.Ficha }, "IX_tb_MovsContaIN_4");

            entity.Property(e => e.CuentaContDep)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cuenta_contDEP");
            entity.Property(e => e.CveBanco).HasColumnName("cve_banco");
            entity.Property(e => e.CveCuentaBco).HasColumnName("cve_cuentaBco");
            entity.Property(e => e.CveGuiaestatusCa).HasColumnName("cve_guiaestatusCA");
            entity.Property(e => e.CveGuiaestatusCo).HasColumnName("cve_guiaestatusCO");
            entity.Property(e => e.CveGuiaestatusPa).HasColumnName("cve_guiaestatusPA");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaComp).HasColumnType("datetime");
            entity.Property(e => e.Ficha)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Ivag).HasColumnName("IVAG");
            entity.Property(e => e.NomBanco)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_banco");
            entity.Property(e => e.NumCuentaBco)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Num_CuentaBco");
            entity.Property(e => e.Poliza)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("poliza");
            entity.Property(e => e.PorcIva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PorcIVA");
            entity.Property(e => e.RetIvag).HasColumnName("RetIVAG");
        });

        modelBuilder.Entity<TbMovsCte>(entity =>
        {
            entity.HasKey(e => e.CveMov);

            entity.ToTable("tb_MovsCte");

            entity.Property(e => e.CveMov)
                .ValueGeneratedNever()
                .HasColumnName("Cve_mov");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveConcepto).HasColumnName("cve_concepto");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.TipoMov)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TbNotaCaCr>(entity =>
        {
            entity.HasKey(e => e.CveNotaCaCr);

            entity.ToTable("tb_NotaCaCr");

            entity.HasIndex(e => new { e.CveGuia, e.Aplicada }, "IDX_Tb_NotaCaCr_CveGuiaAplicada");

            entity.HasIndex(e => e.CveGuia, "IDX_tb_NotaCaCr_CveGuia");

            entity.HasIndex(e => new { e.Prefijo, e.Consec }, "IX_tb_NotaCaCr");

            entity.HasIndex(e => e.CveOficina, "IX_tb_NotaCaCr_1");

            entity.HasIndex(e => e.CveNotaCaCr, "IX_tb_NotaCaCr_2");

            entity.HasIndex(e => e.CveCliente, "IX_tb_NotaCaCr_3");

            entity.HasIndex(e => e.NumGuia, "idx_tb_NotaCaCr_NumGia");

            entity.Property(e => e.CveNotaCaCr)
                .ValueGeneratedNever()
                .HasColumnName("Cve_NotaCaCr");
            entity.Property(e => e.Autoriza)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autoriza");
            entity.Property(e => e.CadenaOriginal).HasMaxLength(2000);
            entity.Property(e => e.CiudadCte)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadCte");
            entity.Property(e => e.ColoniaCte)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaCte");
            entity.Property(e => e.Concepto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Cpcte)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPCte");
            entity.Property(e => e.CveCiudadCte).HasColumnName("cve_ciudadCte");
            entity.Property(e => e.CveCliente).HasColumnName("cve_Cliente");
            entity.Property(e => e.CveEstadoCte).HasColumnName("cve_estadoCte");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveMotivo).HasColumnName("cve_motivo");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CvePreNotaCaCr).HasColumnName("cve_PreNotaCaCr");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.DescMotivo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("desc_motivo");
            entity.Property(e => e.DescOficina)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_Oficina");
            entity.Property(e => e.DireccionCte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionCte");
            entity.Property(e => e.EstadoCte)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoCte");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FormaPagoCo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FormaPagoCO");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NombreCte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreCte");
            entity.Property(e => e.NumExtCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.NumIntCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumNotaCaCr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_notaCaCr");
            entity.Property(e => e.ObserCancela)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("obserCancela");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcCte)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcCte");
            entity.Property(e => e.Sello).HasMaxLength(1000);
            entity.Property(e => e.TelCte)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telCte");
            entity.Property(e => e.TipoComprobante).HasColumnName("tipoComprobante");
            entity.Property(e => e.Tipocambio).HasColumnName("tipocambio");
            entity.Property(e => e.Total).HasColumnName("total");
            entity.Property(e => e.UniMedCo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UniMedCO");
            entity.Property(e => e.UsoCfdi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("UsoCFDI");
            entity.Property(e => e.XmlCfd)
                .IsUnicode(false)
                .HasColumnName("xmlCFD");
        });

        modelBuilder.Entity<TbNotaCaCrTemp>(entity =>
        {
            entity.HasKey(e => e.CveNotaCaCr);

            entity.ToTable("tb_NotaCaCrTemp");

            entity.HasIndex(e => e.NumNotaCaCr, "idx_tb_NotaCaCrTemp_NotaCaCr");

            entity.Property(e => e.CveNotaCaCr)
                .ValueGeneratedNever()
                .HasColumnName("Cve_NotaCaCr");
            entity.Property(e => e.Autoriza)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("autoriza");
            entity.Property(e => e.CadenaOriginal).HasMaxLength(2000);
            entity.Property(e => e.CiudadCte)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadCte");
            entity.Property(e => e.ColoniaCte)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaCte");
            entity.Property(e => e.Concepto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Cpcte)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPCte");
            entity.Property(e => e.CveCiudadCte).HasColumnName("cve_ciudadCte");
            entity.Property(e => e.CveCliente).HasColumnName("cve_Cliente");
            entity.Property(e => e.CveEstadoCte).HasColumnName("cve_estadoCte");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.DescOficina)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_Oficina");
            entity.Property(e => e.DireccionCte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionCte");
            entity.Property(e => e.EstadoCte)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoCte");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FormaPagoCo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FormaPagoCO");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NombreCte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreCte");
            entity.Property(e => e.NumExtCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.NumIntCte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumNotaCaCr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_notaCaCr");
            entity.Property(e => e.ObserCancela)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("obserCancela");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcCte)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcCte");
            entity.Property(e => e.Sello).HasMaxLength(1000);
            entity.Property(e => e.TelCte)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telCte");
            entity.Property(e => e.TipoComprobante).HasColumnName("tipoComprobante");
            entity.Property(e => e.Tipocambio).HasColumnName("tipocambio");
            entity.Property(e => e.Total).HasColumnName("total");
            entity.Property(e => e.UniMedCo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UniMedCO");
            entity.Property(e => e.UsoCfdi)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("UsoCFDI");
        });

        modelBuilder.Entity<TbNotaCaCrTimbre>(entity =>
        {
            entity.HasKey(e => e.CveNotaCaCr);

            entity.ToTable("tb_NotaCaCrTimbre");

            entity.HasIndex(e => e.NumNotaCaCr, "idx_tb_NotaCaCrTimbre_numNotaCaCr");

            entity.HasIndex(e => e.Uuid, "idx_tb_NotaCaCrTimbre_uuid");

            entity.Property(e => e.CveNotaCaCr)
                .ValueGeneratedNever()
                .HasColumnName("cve_NotaCaCr");
            entity.Property(e => e.AcuseCancela).IsUnicode(false);
            entity.Property(e => e.CadenaOriTfd)
                .HasColumnType("text")
                .HasColumnName("cadenaOriTFD");
            entity.Property(e => e.Certificado)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CertificadoSat)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CertificadoSAT");
            entity.Property(e => e.DescEstatusCancela)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("desc_EstatusCancela");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaTimbre).HasColumnType("datetime");
            entity.Property(e => e.NumNotaCaCr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("num_NotaCaCr");
            entity.Property(e => e.Pdf).HasColumnName("PDF");
            entity.Property(e => e.QrCode).HasColumnType("image");
            entity.Property(e => e.SelloCfdi)
                .IsUnicode(false)
                .HasColumnName("selloCfdi");
            entity.Property(e => e.SelloSat)
                .HasMaxLength(1000)
                .HasColumnName("SelloSAT");
            entity.Property(e => e.Tfd)
                .IsUnicode(false)
                .HasColumnName("tfd");
            entity.Property(e => e.Uuid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UUID");
            entity.Property(e => e.Xml)
                .IsUnicode(false)
                .HasColumnName("xml");
            entity.Property(e => e.XmlOri).IsUnicode(false);
        });

        modelBuilder.Entity<TbNotaCredito>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_NotaCredito");

            entity.Property(e => e.Colonia)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("colonia");
            entity.Property(e => e.ConsecNc).HasColumnName("ConsecNC");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveNotaCredito).HasColumnName("cve_NotaCredito");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.DescNotaCredito)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("desc_NotaCredito");
            entity.Property(e => e.Direccion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaPago).HasColumnType("datetime");
            entity.Property(e => e.NomCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_cliente");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Poblacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("poblacion");
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfc");
        });

        modelBuilder.Entity<TbOficina>(entity =>
        {
            entity.HasKey(e => e.CveOficina);

            entity.ToTable("tb_Oficina");

            entity.HasIndex(e => e.CveOriTarKgs, "idx_GrupoTar");

            entity.Property(e => e.CveOficina).HasColumnName("Cve_Oficina");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("abreviatura");
            entity.Property(e => e.Colonia)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("COLONIA");
            entity.Property(e => e.ConsecNc).HasColumnName("consecNC");
            entity.Property(e => e.Cp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CP");
            entity.Property(e => e.CuentaEmp)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CuentaIva)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cuentaIVA");
            entity.Property(e => e.CveCiudad).HasColumnName("cve_ciudad");
            entity.Property(e => e.CveConceptoGto).HasColumnName("Cve_ConceptoGto");
            entity.Property(e => e.CveDestino).HasColumnName("CVE_DESTINO");
            entity.Property(e => e.CveEmpRep).HasColumnName("Cve_EmpRep");
            entity.Property(e => e.CveEmpresa).HasColumnName("CVE_EMPRESA");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
            entity.Property(e => e.CveEstatuscob).HasColumnName("CVE_ESTATUSCOB");
            entity.Property(e => e.CveNomina)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Cve_nomina");
            entity.Property(e => e.CveOriTarKgs).HasColumnName("cve_OriTarKgs");
            entity.Property(e => e.CveRespCont).HasColumnName("cve_respCont");
            entity.Property(e => e.CveSatColonia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Colonia");
            entity.Property(e => e.CveSatEstado)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Estado");
            entity.Property(e => e.CveSatLocalidad)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Localidad");
            entity.Property(e => e.CveSatMunicipio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CveSAT_Municipio");
            entity.Property(e => e.CveSerieFac2).HasColumnName("Cve_SerieFac2");
            entity.Property(e => e.CveSerieNc2).HasColumnName("Cve_SerieNC2");
            entity.Property(e => e.CveSerieNca).HasColumnName("cve_serieNCa");
            entity.Property(e => e.CveSerieSus).HasColumnName("Cve_SerieSus");
            entity.Property(e => e.CveSerieVal).HasColumnName("cve_serieVal");
            entity.Property(e => e.CveSeriefac).HasColumnName("CVE_SERIEFAC");
            entity.Property(e => e.CveSerienc).HasColumnName("CVE_SERIENC");
            entity.Property(e => e.CveUsuAutViaje).HasColumnName("Cve_UsuAutViaje");
            entity.Property(e => e.CveUsuGerente).HasColumnName("cve_usuGerente");
            entity.Property(e => e.CveZona).HasColumnName("cve_zona");
            entity.Property(e => e.CveZonahorario).HasColumnName("CVE_ZONAHORARIO");
            entity.Property(e => e.DepNomina).HasColumnName("Dep_nomina");
            entity.Property(e => e.DescOficina)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_oficina");
            entity.Property(e => e.DirPortal)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Grupo).HasColumnName("grupo");
            entity.Property(e => e.Latitud)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LATITUD");
            entity.Property(e => e.Longitud)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LONGITUD");
            entity.Property(e => e.Main).HasColumnName("MAIN");
            entity.Property(e => e.NomOficinaPag)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_oficinaPag");
            entity.Property(e => e.NomPortal)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NomRespCont)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_respCont");
            entity.Property(e => e.Numext)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMEXT");
            entity.Property(e => e.Numint)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUMINT");
            entity.Property(e => e.OrdenCtrlDiso).HasColumnName("OrdenCtrlDIso");
            entity.Property(e => e.Pagina).HasColumnName("pagina");
            entity.Property(e => e.PesoMinRe).HasColumnName("PesoMinRE");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("PREFIJO");
            entity.Property(e => e.Servidor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("servidor");
            entity.Property(e => e.Tels)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tels");
        });

        modelBuilder.Entity<TbOficinaPrefijo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_OficinaPrefijo");

            entity.Property(e => e.CveOficina).HasColumnName("Cve_Oficina");
            entity.Property(e => e.CveOficinaDest).HasColumnName("Cve_OficinaDest");
            entity.Property(e => e.CveSerie).HasColumnName("cve_serie");
        });

        modelBuilder.Entity<TbOriTarKg>(entity =>
        {
            entity.HasKey(e => e.CveOriTarKgs);

            entity.ToTable("tb_OriTarKgs");

            entity.Property(e => e.CveOriTarKgs)
                .ValueGeneratedNever()
                .HasColumnName("cve_OriTarKgs");
            entity.Property(e => e.DescOriTarKgs)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("desc_OriTarKgs");
        });

        modelBuilder.Entity<TbPcConfirma>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_PcConfirma");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.KeyCob)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbPrivilegio>(entity =>
        {
            entity.HasKey(e => new { e.CveRol, e.CvePrograma }).HasName("PK__tb_privi__35C2F7B2322242A7");

            entity.ToTable("tb_privilegio");

            entity.Property(e => e.CveRol).HasColumnName("cve_rol");
            entity.Property(e => e.CvePrograma).HasColumnName("cve_programa");
        });

        modelBuilder.Entity<TbPrivilegioResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_privilegio_RESP");

            entity.Property(e => e.CvePrograma).HasColumnName("cve_programa");
            entity.Property(e => e.CveRol).HasColumnName("cve_rol");
        });

        modelBuilder.Entity<TbPrivilegioX>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_privilegio_x");

            entity.Property(e => e.CvePrograma).HasColumnName("cve_programa");
            entity.Property(e => e.CveRol).HasColumnName("cve_rol");
        });

        modelBuilder.Entity<TbPrograma>(entity =>
        {
            entity.HasKey(e => e.CvePrograma);

            entity.ToTable("tb_programa");

            entity.Property(e => e.CvePrograma)
                .ValueGeneratedNever()
                .HasColumnName("Cve_programa");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.Admin).HasColumnName("ADMIN");
            entity.Property(e => e.CveOfiCred).HasColumnName("cve_OfiCred");
            entity.Property(e => e.CveOficina).HasColumnName("cve_OFICINA");
            entity.Property(e => e.CveZona).HasColumnName("cve_zona");
            entity.Property(e => e.Exclusivo).HasColumnName("EXCLUSIVO");
            entity.Property(e => e.Modulo).HasColumnName("modulo");
            entity.Property(e => e.Modulo2).HasColumnName("MODULO2");
            entity.Property(e => e.NomPrograma)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_programa");
            entity.Property(e => e.Notas)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("notas");
            entity.Property(e => e.Orden).HasColumnName("orden");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PREFIJO");
            entity.Property(e => e.PrefijoFacElec)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<TbPropietario>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_Propietario");

            entity.Property(e => e.Contacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CONTACTO");
            entity.Property(e => e.CvePropietario).HasColumnName("Cve_propietario");
            entity.Property(e => e.CveSatTipoPerm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CveSAT_TipoPerm");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.NomPropietario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_propietario");
            entity.Property(e => e.Permisionario).HasColumnName("PERMISIONARIO");
            entity.Property(e => e.PermisoSct)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PermisoSCT");
            entity.Property(e => e.Tels)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TELS");
        });

        modelBuilder.Entity<TbPuesto>(entity =>
        {
            entity.HasKey(e => e.CvePuesto);

            entity.ToTable("tb_puesto");

            entity.Property(e => e.CvePuesto).HasColumnName("Cve_puesto");
            entity.Property(e => e.NomPuesto)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nom_puesto");
        });

        modelBuilder.Entity<TbRegiman>(entity =>
        {
            entity.HasKey(e => new { e.FechaIni, e.FechaFin });

            entity.ToTable("tb_Regimen");

            entity.Property(e => e.Regimen)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("regimen");
        });

        modelBuilder.Entity<TbRemision>(entity =>
        {
            entity.HasKey(e => e.CveRemision);

            entity.ToTable("tb_Remision");

            entity.HasIndex(e => new { e.CveRemision, e.FechaAlta }, "IX_tb_Remision_1");

            entity.HasIndex(e => e.CveGuia, "IX_tb_Remision_5");

            entity.Property(e => e.CveRemision)
                .ValueGeneratedNever()
                .HasColumnName("Cve_remision");
            entity.Property(e => e.ActualizaObs).HasColumnName("actualizaObs");
            entity.Property(e => e.Caja).HasColumnName("caja");
            entity.Property(e => e.Cita).HasColumnName("cita");
            entity.Property(e => e.CiudadDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadDes");
            entity.Property(e => e.CiudadPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadPaga");
            entity.Property(e => e.CiudadRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ciudadRem");
            entity.Property(e => e.ColoniaDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaDes");
            entity.Property(e => e.ColoniaPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaPaga");
            entity.Property(e => e.ColoniaRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("coloniaRem");
            entity.Property(e => e.Comanda)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("comanda");
            entity.Property(e => e.Cppaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPPaga");
            entity.Property(e => e.CveCamion).HasColumnName("cve_camion");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_ciudadDes");
            entity.Property(e => e.CveCiudadPaga).HasColumnName("cve_ciudadPaga");
            entity.Property(e => e.CveCiudadRem).HasColumnName("cve_ciudadRem");
            entity.Property(e => e.CveClienteDes).HasColumnName("cve_ClienteDes");
            entity.Property(e => e.CveClientePaga).HasColumnName("cve_ClientePaga");
            entity.Property(e => e.CveClienteRem).HasColumnName("cve_ClienteRem");
            entity.Property(e => e.CveCobrador).HasColumnName("cve_cobrador");
            entity.Property(e => e.CveEmpRecibe).HasColumnName("cve_empRecibe");
            entity.Property(e => e.CveEmpRecolecta).HasColumnName("cve_empRecolecta");
            entity.Property(e => e.CveEstadoDes).HasColumnName("cve_estadoDes");
            entity.Property(e => e.CveEstadoPaga).HasColumnName("cve_estadoPaga");
            entity.Property(e => e.CveEstadoRem).HasColumnName("cve_estadoRem");
            entity.Property(e => e.CveEstatus).HasColumnName("CVE_ESTATUS");
            entity.Property(e => e.CveEstibador).HasColumnName("cve_estibador");
            entity.Property(e => e.CveGuia).HasColumnName("CVE_GUIA");
            entity.Property(e => e.CveLiquidacion).HasColumnName("cve_liquidacion");
            entity.Property(e => e.CveManiobra).HasColumnName("cve_maniobra");
            entity.Property(e => e.CveMaterial).HasColumnName("cve_Material");
            entity.Property(e => e.CveMoneda).HasColumnName("cve_moneda");
            entity.Property(e => e.CveOfiDes).HasColumnName("cve_ofiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveOperador).HasColumnName("cve_operador");
            entity.Property(e => e.CveUsuario).HasColumnName("cve_usuario");
            entity.Property(e => e.DescCamion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_camion");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("DESC_ESTATUS");
            entity.Property(e => e.DescMaterial)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_material");
            entity.Property(e => e.DescOfiDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiDes");
            entity.Property(e => e.DescOfiOri)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_OfiOri");
            entity.Property(e => e.DireccionDes)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionDes");
            entity.Property(e => e.DireccionPaga)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionPaga");
            entity.Property(e => e.DireccionRem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccionRem");
            entity.Property(e => e.EmailDes)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailRem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Entrega).HasColumnName("entrega");
            entity.Property(e => e.EntregarEn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EstadoDes)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoDes");
            entity.Property(e => e.EstadoPaga)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoPaga");
            entity.Property(e => e.EstadoRem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estadoRem");
            entity.Property(e => e.Estante)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estante");
            entity.Property(e => e.Facturado).HasColumnName("facturado");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaMan).HasColumnType("datetime");
            entity.Property(e => e.Fechaentrega)
                .HasColumnType("datetime")
                .HasColumnName("FECHAENTREGA");
            entity.Property(e => e.Incobrable).HasColumnName("INCOBRABLE");
            entity.Property(e => e.Iva).HasColumnName("IVA");
            entity.Property(e => e.Kms).HasColumnName("kms");
            entity.Property(e => e.Maniobras).HasColumnName("maniobras");
            entity.Property(e => e.NomCobrador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_cobrador");
            entity.Property(e => e.NomEmpRecibe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_empRecibe");
            entity.Property(e => e.NomEmpRecolecta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_EmpRecolecta");
            entity.Property(e => e.NomOperador)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_operador");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.NombreDes)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreDes");
            entity.Property(e => e.NombrePaga)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombrePaga");
            entity.Property(e => e.NombreRem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreRem");
            entity.Property(e => e.NumExtPaga)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NumIntPaga)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ObserMan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.Poliza)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("poliza");
            entity.Property(e => e.PreGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("preGuia");
            entity.Property(e => e.RecogerEn)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("recogerEn");
            entity.Property(e => e.Recoleccion).HasColumnName("recoleccion");
            entity.Property(e => e.RetIva).HasColumnName("RetIVA");
            entity.Property(e => e.RfcDes)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcDes");
            entity.Property(e => e.RfcPaga)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcPaga");
            entity.Property(e => e.RfcRem)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("rfcRem");
            entity.Property(e => e.TelDes)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("telDes");
            entity.Property(e => e.TelPaga)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telPaga");
            entity.Property(e => e.TelRem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telRem");
            entity.Property(e => e.Tipocambio).HasColumnName("tipocambio");
            entity.Property(e => e.Total).HasColumnName("total");
        });

        modelBuilder.Entity<TbRemisionDetalle>(entity =>
        {
            entity.HasKey(e => e.CveRemisionDet);

            entity.ToTable("tb_RemisionDetalle");

            entity.HasIndex(e => e.CveRemision, "IX_tb_RemisionDetalle_CG");

            entity.Property(e => e.CveRemisionDet)
                .ValueGeneratedNever()
                .HasColumnName("Cve_RemisionDet");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Contenido)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveRemision).HasColumnName("Cve_Remision");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.Kgs).HasColumnName("kgs");
            entity.Property(e => e.Renglon).HasColumnName("renglon");
        });

        modelBuilder.Entity<TbReporte>(entity =>
        {
            entity.HasKey(e => e.CvePrograma);

            entity.ToTable("tb_REPORTE");

            entity.Property(e => e.CvePrograma)
                .ValueGeneratedNever()
                .HasColumnName("Cve_programa");
            entity.Property(e => e.Encabezado)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Escala).HasColumnName("escala");
            entity.Property(e => e.Lineas)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("lineas");
            entity.Property(e => e.MDer).HasColumnName("mDer");
            entity.Property(e => e.MEnc).HasColumnName("mEnc");
            entity.Property(e => e.MInf).HasColumnName("mInf");
            entity.Property(e => e.MIzq).HasColumnName("mIzq");
            entity.Property(e => e.MPie).HasColumnName("mPie");
            entity.Property(e => e.MSup).HasColumnName("mSup");
            entity.Property(e => e.NumPag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TbRol>(entity =>
        {
            entity.HasKey(e => e.CveRol).HasName("PK__tb_rol__75F5DE032F45D5FC");

            entity.ToTable("tb_rol");

            entity.Property(e => e.CveRol)
                .ValueGeneratedNever()
                .HasColumnName("Cve_rol");
            entity.Property(e => e.DescRol)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_rol");
        });

        modelBuilder.Entity<TbRolResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_rol_RESP");

            entity.Property(e => e.CveRol).HasColumnName("Cve_rol");
            entity.Property(e => e.DescRol)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_rol");
        });

        modelBuilder.Entity<TbRolX>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_rol_x");

            entity.Property(e => e.CveRol).HasColumnName("Cve_rol");
            entity.Property(e => e.DescRol)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("desc_rol");
        });

        modelBuilder.Entity<TbRutum>(entity =>
        {
            entity.HasKey(e => e.CveRuta);

            entity.ToTable("tb_Ruta");

            entity.Property(e => e.CveRuta)
                .ValueGeneratedNever()
                .HasColumnName("Cve_ruta");
            entity.Property(e => e.Califica1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Califica2)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Califica3)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DescRuta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("desc_ruta");
            entity.Property(e => e.Dias).HasColumnName("dias");
            entity.Property(e => e.Kms).HasColumnName("kms");
            entity.Property(e => e.MontoMaxLiqTra).HasColumnName("MontoMaxLiqTRA");
            entity.Property(e => e.Sueldo).HasColumnName("SUELDO");
        });

        modelBuilder.Entity<TbSerie>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_Serie");

            entity.Property(e => e.ConsecFac).HasColumnName("consec_fac");
            entity.Property(e => e.CveSerie).HasColumnName("Cve_serie");
            entity.Property(e => e.FechaAprobacion).HasColumnType("datetime");
            entity.Property(e => e.FechaAprobacion2).HasColumnType("datetime");
            entity.Property(e => e.HoraAprobacion)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.HoraAprobacion2)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PrefijoFac)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("prefijo_fac");
        });

        modelBuilder.Entity<TbSerieFolio>(entity =>
        {
            entity.HasKey(e => new { e.CveSerie, e.FolioInicial, e.FolioFinal });

            entity.ToTable("tb_SerieFolios");

            entity.Property(e => e.CveSerie).HasColumnName("Cve_serie");
            entity.Property(e => e.FechaAprobacion).HasColumnType("datetime");
            entity.Property(e => e.HoraAprobacion)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TbSucursal>(entity =>
        {
            entity.HasKey(e => e.CveSucursal);

            entity.ToTable("tb_sucursal");

            entity.Property(e => e.CveSucursal).HasColumnName("Cve_sucursal");
            entity.Property(e => e.Contacto)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("contacto");
            entity.Property(e => e.CveBanco).HasColumnName("cve_banco");
            entity.Property(e => e.NomSucursal)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_sucursal");
            entity.Property(e => e.NumSucursal)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("num_sucursal");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<TbTarifa>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_Tarifa");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
        });

        modelBuilder.Entity<TbTarifaCc>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TarifaCC");

            entity.Property(e => e.CveOfiDes).HasColumnName("cve_OfiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.Kms).HasColumnName("kms");
        });

        modelBuilder.Entity<TbTarifaCitum>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_TarifaCita");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
        });

        modelBuilder.Entity<TbTarifaCte>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_TarifaCte");

            entity.HasIndex(e => new { e.CveOficinaOri, e.CveOficinaDes, e.TipoCarga }, "IX_tb_TarifaCte");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveOficinaDes).HasColumnName("cve_OficinaDes");
            entity.Property(e => e.CveOficinaOri).HasColumnName("cve_oficinaOri");
            entity.Property(e => e.Destinoant).HasColumnName("DESTINOANT");
            entity.Property(e => e.Estatus).HasColumnName("estatus");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Pesomax).HasColumnName("PESOMAX");
            entity.Property(e => e.Tarifa).HasColumnName("tarifa");
            entity.Property(e => e.Vigencia)
                .HasColumnType("datetime")
                .HasColumnName("VIGENCIA");
        });

        modelBuilder.Entity<TbTarifaCteResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TarifaCte_RESP");

            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveOficinaDes).HasColumnName("cve_OficinaDes");
            entity.Property(e => e.CveOficinaOri).HasColumnName("cve_oficinaOri");
            entity.Property(e => e.CveTarifa).HasColumnName("cve_tarifa");
            entity.Property(e => e.Destinoant).HasColumnName("DESTINOANT");
            entity.Property(e => e.Estatus).HasColumnName("estatus");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Pesomax).HasColumnName("PESOMAX");
            entity.Property(e => e.Tarifa).HasColumnName("tarifa");
            entity.Property(e => e.Vigencia)
                .HasColumnType("datetime")
                .HasColumnName("VIGENCIA");
        });

        modelBuilder.Entity<TbTarifaEmpaque>(entity =>
        {
            entity.HasKey(e => e.CveTarifa).HasName("PK_tb_TarifaEmp");

            entity.ToTable("tb_TarifaEmpaque");

            entity.HasIndex(e => new { e.CveOficinaOri, e.CveOficinaDes, e.CveEmpaque }, "IX_tb_TarifaEmpaque");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveOficinaDes).HasColumnName("cve_OficinaDes");
            entity.Property(e => e.CveOficinaOri).HasColumnName("cve_oficinaOri");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.Tarifa).HasColumnName("tarifa");
        });

        modelBuilder.Entity<TbTarifaKm>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_TarifaKms");

            entity.HasIndex(e => new { e.Tipo, e.KmsIni, e.KmsFin }, "IDX_TB_TarifaKms_TipoKmsIniKmsFin");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
        });

        modelBuilder.Entity<TbTarifaKmsGranel>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_TarifaKmsGranel");

            entity.HasIndex(e => new { e.KmsIni, e.KmsFin }, "IDX_TB_TarifaKmsGRANEL_TipoKmsIniKmsFin");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
        });

        modelBuilder.Entity<TbTarifaKmsLiq>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_TarifaKmsLIQ");

            entity.HasIndex(e => new { e.KmsIni, e.KmsFin }, "IDX_TB_TarifaKmsLIQ_TipoKmsIniKmsFin");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
        });

        modelBuilder.Entity<TbTarifaKmsLtl>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_TarifaKmsLTL");

            entity.HasIndex(e => new { e.KmsIni, e.KmsFin }, "IDX_TB_TarifaKmsLTL_TipoKmsIniKmsFin");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
        });

        modelBuilder.Entity<TbTarifaMan>(entity =>
        {
            entity.HasKey(e => e.CveTarifa);

            entity.ToTable("tb_tarifaMan");

            entity.HasIndex(e => new { e.CveCliente, e.CveEmpaque }, "IX_tb_tarifaMan");

            entity.Property(e => e.CveTarifa)
                .ValueGeneratedNever()
                .HasColumnName("cve_tarifa");
            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.TarifaDes).HasColumnName("tarifaDes");
            entity.Property(e => e.TarifaEst).HasColumnName("tarifaEst");
        });

        modelBuilder.Entity<TbTarifaOriDe>(entity =>
        {
            entity.HasKey(e => new { e.CveOfiOri, e.CveDestino });

            entity.ToTable("tb_TarifaOriDes");

            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbTarifaPaq>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TarifaPAQ");

            entity.Property(e => e.CveOfiDes).HasColumnName("cve_OfiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveTarifa).HasColumnName("cve_tarifa");
        });

        modelBuilder.Entity<TbTarifaPesoMin>(entity =>
        {
            entity.HasKey(e => new { e.CveOfiOri, e.CveOfiDes, e.PesoMin });

            entity.ToTable("tb_TarifaPesoMin");

            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveOfiDes).HasColumnName("cve_ofiDes");
        });

        modelBuilder.Entity<TbTarifaPq>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino });

            entity.ToTable("tb_TarifaPQ");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbTarifaPromo>(entity =>
        {
            entity.HasKey(e => new { e.CveOfiOri, e.CveDestino });

            entity.ToTable("tb_TarifaPromo");

            entity.Property(e => e.CveOfiOri).HasColumnName("cve_ofiOri");
            entity.Property(e => e.CveDestino).HasColumnName("cve_Destino");
        });

        modelBuilder.Entity<TbTarifaXempaque>(entity =>
        {
            entity.HasKey(e => new { e.TipoEmpaque, e.CveOrigen, e.CveDestino, e.Desde, e.Hasta });

            entity.ToTable("tb_TarifaXEmpaque");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
        });

        modelBuilder.Entity<TbTarifaXkg>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta });

            entity.ToTable("tb_TarifaXKg");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
        });

        modelBuilder.Entity<TbTarifaXkgCte>(entity =>
        {
            entity.HasKey(e => new { e.CveCliente, e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_TarifaXKgCte_1");

            entity.ToTable("tb_TarifaXKgCte");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
        });

        modelBuilder.Entity<TbTarifaXkgCteResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TarifaXKgCte_RESP");

            entity.Property(e => e.CveCliente).HasColumnName("cve_cliente");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
        });

        modelBuilder.Entity<TbTarifaXkgOld>(entity =>
        {
            entity.HasKey(e => new { e.CveOrigen, e.CveDestino, e.Desde, e.Hasta }).HasName("PK_tb_TarifaXKg_1");

            entity.ToTable("tb_TarifaXKg_OLD");

            entity.Property(e => e.CveOrigen).HasColumnName("cve_Origen");
            entity.Property(e => e.CveDestino).HasColumnName("cve_destino");
            entity.Property(e => e.CveEstado).HasColumnName("cve_estado");
        });

        modelBuilder.Entity<TbTempDetGuium>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TempDetGuia");

            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Contenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.Contenido2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CONtenido2");
            entity.Property(e => e.CveEmpaque).HasColumnName("cve_empaque");
            entity.Property(e => e.CveSatProdCartaPorteSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_ProdCartaPorteSAT");
            entity.Property(e => e.CveSatUniMedSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cveSAT_UniMedSAT");
            entity.Property(e => e.CveTempDetGuia).HasColumnName("cve_tempDetGuia");
            entity.Property(e => e.DescEmpaque)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_empaque");
            entity.Property(e => e.DescProdCartaPorteSat)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("desc_ProdCartaPorteSAT");
            entity.Property(e => e.Kgs).HasColumnName("kgs");
            entity.Property(e => e.MatPeligroso)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Renglon).HasColumnName("renglon");
            entity.Property(e => e.Tipo).HasColumnName("tipo");
        });

        modelBuilder.Entity<TbTempEmplHist>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TempEmplHist");

            entity.HasIndex(e => e.CveTempEmplHist, "IX_tb_TempEmplHist");

            entity.Property(e => e.CveEmpleado).HasColumnName("Cve_empleado");
            entity.Property(e => e.CveTempEmplHist).HasColumnName("Cve_TempEmplHist");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
        });

        modelBuilder.Entity<TbTempGuiasCtrlD>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TempGuiasCtrlD");

            entity.HasIndex(e => new { e.CveTempGuiasCtrlD, e.CveGuia, e.CveCiudadDes }, "IX_tb_TempGuiasCtrlD");

            entity.HasIndex(e => e.CveTempGuiasCtrlD, "IX_tb_TempGuiasCtrlD_1");

            entity.Property(e => e.CiudadDes)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Condpago).HasColumnName("CONDPAGO");
            entity.Property(e => e.Consec).HasColumnName("consec");
            entity.Property(e => e.CveCiudadDes).HasColumnName("cve_ciudadDes");
            entity.Property(e => e.CveEstatus).HasColumnName("CVE_ESTATUS");
            entity.Property(e => e.CveGuia).HasColumnName("CVE_GUIA");
            entity.Property(e => e.CveGuiaestatus).HasColumnName("cve_guiaestatus");
            entity.Property(e => e.CveTempGuiasCtrlD).HasColumnName("cve_TempGuiasCtrlD");
            entity.Property(e => e.DescEstatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DESC_ESTATUS");
            entity.Property(e => e.Fechaalta)
                .HasColumnType("datetime")
                .HasColumnName("FECHAALTA");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NUM_GUIA");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("prefijo");
        });

        modelBuilder.Entity<TbTempGuium>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TempGuia");

            entity.HasIndex(e => e.CveTempGuia, "IX_tb_TempGuia");

            entity.HasIndex(e => e.CveTempGuia, "IX_tb_TempGuia_1");

            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveGuiaEstatus).HasColumnName("cve_guiaEstatus");
            entity.Property(e => e.CveReferencia).HasColumnName("cve_referencia");
            entity.Property(e => e.CveTempGuia).HasColumnName("cve_tempGuia");
            entity.Property(e => e.NumGuia)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("num_guia");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.Referencia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("referencia");
            entity.Property(e => e.Referencia2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REFERENCIA2");
        });

        modelBuilder.Entity<TbTempOficina>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TempOficina");

            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveTempOficina).HasColumnName("cve_TempOficina");
        });

        modelBuilder.Entity<TbTempProg>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_TempProg");

            entity.HasIndex(e => new { e.CveTempProg, e.Refe }, "IX_tb_TempProg_numGuia");

            entity.Property(e => e.CvePrograma).HasColumnName("cve_programa");
            entity.Property(e => e.CveTempProg).HasColumnName("cve_TempProg");
            entity.Property(e => e.Refe)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("refe");
            entity.Property(e => e.Referencia)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("referencia");
        });

        modelBuilder.Entity<TbUsuAgeVtum>(entity =>
        {
            entity.HasKey(e => new { e.CveUsuario, e.CveAgeVta });

            entity.ToTable("tb_UsuAgeVta");

            entity.HasIndex(e => new { e.CveUsuario, e.CveAgeVta }, "idx_tb_UsuAgeVta");

            entity.Property(e => e.CveUsuario).HasColumnName("CVE_USUARIO");
            entity.Property(e => e.CveAgeVta).HasColumnName("cve_AgeVta");
        });

        modelBuilder.Entity<TbUsuario>(entity =>
        {
            entity.HasKey(e => e.CveUsuario).HasName("PK__tb_usuar__A661A8B52C696951");

            entity.ToTable("tb_usuario");

            entity.HasIndex(e => new { e.CveAgeVta, e.Activo }, "IDX_TB_Usu_AgeVta_Activo");

            entity.HasIndex(e => new { e.CveUsuario, e.CveAgeVta }, "IDX_TB_Usu_Usu_AgeVta");

            entity.Property(e => e.CveUsuario)
                .ValueGeneratedNever()
                .HasColumnName("Cve_usuario");
            entity.Property(e => e.Agevta).HasColumnName("AGEVTA");
            entity.Property(e => e.AuditorIsoc).HasColumnName("AuditorISOC");
            entity.Property(e => e.Auditoriso1).HasColumnName("AUDITORISO1");
            entity.Property(e => e.Auditoriso2).HasColumnName("AUDITORISO2");
            entity.Property(e => e.Bloque).HasColumnName("bloque");
            entity.Property(e => e.BloqueaContab).HasColumnName("bloqueaContab");
            entity.Property(e => e.BloqueaFacElec).HasColumnName("bloqueaFacElec");
            entity.Property(e => e.BloqueaIso).HasColumnName("bloqueaISO");
            entity.Property(e => e.BloqueaPaq).HasColumnName("bloqueaPaq");
            entity.Property(e => e.BloqueaTaller).HasColumnName("bloqueaTaller");
            entity.Property(e => e.BloqueaTrafico).HasColumnName("bloqueaTrafico");
            entity.Property(e => e.CuentasCob)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("cuentasCob");
            entity.Property(e => e.CveAgeVta).HasColumnName("Cve_AgeVta");
            entity.Property(e => e.CveAutoriza)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CveCliente).HasColumnName("CVE_CLIENTE");
            entity.Property(e => e.CveDepto).HasColumnName("cve_depto");
            entity.Property(e => e.CveEjeCta).HasColumnName("cve_EjeCta");
            entity.Property(e => e.CveEmpleado).HasColumnName("cve_empleado");
            entity.Property(e => e.CveOfiCred).HasColumnName("Cve_OfiCred");
            entity.Property(e => e.CveOfiDest).HasColumnName("Cve_OfiDest");
            entity.Property(e => e.CveOfiIso).HasColumnName("cve_OfiISO");
            entity.Property(e => e.CveOfiMain).HasColumnName("cve_OfiMain");
            entity.Property(e => e.CveOfiRev).HasColumnName("cve_OfiREV");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveOperador).HasColumnName("CVE_OPERADOR");
            entity.Property(e => e.CveRol).HasColumnName("cve_rol");
            entity.Property(e => e.CveRolcon).HasColumnName("CVE_ROLCON");
            entity.Property(e => e.CveRoliso).HasColumnName("CVE_ROLISO");
            entity.Property(e => e.CveUsuPaqmex).HasColumnName("cve_UsuPaqmex");
            entity.Property(e => e.DirectorioOc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DirectorioOC");
            entity.Property(e => e.Ejecta).HasColumnName("EJECTA");
            entity.Property(e => e.Email)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.Iniciales)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Pasword)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("pasword");
            entity.Property(e => e.Titulo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("titulo");
            entity.Property(e => e.TodoDirOc).HasColumnName("TodoDirOC");
            entity.Property(e => e.TodosEstatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Usuario)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("usuario");
            entity.Property(e => e.UsuarioBaja)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbUsuarioEstatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_UsuarioEstatus");

            entity.Property(e => e.CveEstatus).HasColumnName("cve_Estatus");
            entity.Property(e => e.CveUsuario).HasColumnName("Cve_usuario");
        });

        modelBuilder.Entity<TbUsuarioOficina>(entity =>
        {
            entity.HasKey(e => new { e.CveUsuario, e.CveOficina });

            entity.ToTable("tb_UsuarioOficina");

            entity.Property(e => e.CveUsuario).HasColumnName("Cve_usuario");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
        });

        modelBuilder.Entity<TbUsuarioResp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_usuario_RESP");

            entity.Property(e => e.Agevta).HasColumnName("AGEVTA");
            entity.Property(e => e.Bloque).HasColumnName("bloque");
            entity.Property(e => e.BloqueaContab).HasColumnName("bloqueaContab");
            entity.Property(e => e.BloqueaFacElec).HasColumnName("bloqueaFacElec");
            entity.Property(e => e.BloqueaIso).HasColumnName("bloqueaISO");
            entity.Property(e => e.BloqueaPaq).HasColumnName("bloqueaPaq");
            entity.Property(e => e.BloqueaTaller).HasColumnName("bloqueaTaller");
            entity.Property(e => e.BloqueaTrafico).HasColumnName("bloqueaTrafico");
            entity.Property(e => e.CuentasCob)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("cuentasCob");
            entity.Property(e => e.CveAgeVta).HasColumnName("Cve_AgeVta");
            entity.Property(e => e.CveAutoriza)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CveDepto).HasColumnName("cve_depto");
            entity.Property(e => e.CveEjeCta).HasColumnName("cve_EjeCta");
            entity.Property(e => e.CveEmpleado).HasColumnName("cve_empleado");
            entity.Property(e => e.CveOfiCred).HasColumnName("Cve_OfiCred");
            entity.Property(e => e.CveOfiDest).HasColumnName("Cve_OfiDest");
            entity.Property(e => e.CveOfiMain).HasColumnName("cve_OfiMain");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveRol).HasColumnName("cve_rol");
            entity.Property(e => e.CveRolcon).HasColumnName("CVE_ROLCON");
            entity.Property(e => e.CveRoliso).HasColumnName("CVE_ROLISO");
            entity.Property(e => e.CveUsuPaqmex).HasColumnName("cve_UsuPaqmex");
            entity.Property(e => e.CveUsuario).HasColumnName("Cve_usuario");
            entity.Property(e => e.Ejecta).HasColumnName("EJECTA");
            entity.Property(e => e.Email)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Pasword)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("pasword");
            entity.Property(e => e.Titulo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("titulo");
            entity.Property(e => e.TodosEstatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Usuario)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("usuario");
        });

        modelBuilder.Entity<TbUsuarioX>(entity =>
        {
            entity.HasKey(e => e.CveUsuario).HasName("PK_tb_usuario");

            entity.ToTable("tb_usuario_x");

            entity.HasIndex(e => new { e.Agevta, e.Activo }, "idx_tb_usuario_AgeVtaAct");

            entity.Property(e => e.CveUsuario)
                .ValueGeneratedNever()
                .HasColumnName("Cve_usuario");
            entity.Property(e => e.AgeActivo).HasDefaultValue(true);
            entity.Property(e => e.Agevta).HasColumnName("AGEVTA");
            entity.Property(e => e.Bloque).HasColumnName("bloque");
            entity.Property(e => e.BloqueaContab).HasColumnName("bloqueaContab");
            entity.Property(e => e.BloqueaFacElec).HasColumnName("bloqueaFacElec");
            entity.Property(e => e.BloqueaIso).HasColumnName("bloqueaISO");
            entity.Property(e => e.BloqueaPaq).HasColumnName("bloqueaPaq");
            entity.Property(e => e.BloqueaTaller).HasColumnName("bloqueaTaller");
            entity.Property(e => e.BloqueaTrafico).HasColumnName("bloqueaTrafico");
            entity.Property(e => e.CuentasCob)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("cuentasCob");
            entity.Property(e => e.CveAgeVta).HasColumnName("Cve_AgeVta");
            entity.Property(e => e.CveAutoriza)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CveDepto).HasColumnName("cve_depto");
            entity.Property(e => e.CveEjeCta).HasColumnName("cve_EjeCta");
            entity.Property(e => e.CveEmpleado).HasColumnName("cve_empleado");
            entity.Property(e => e.CveOfiCred).HasColumnName("Cve_OfiCred");
            entity.Property(e => e.CveOfiDest).HasColumnName("Cve_OfiDest");
            entity.Property(e => e.CveOfiMain).HasColumnName("cve_OfiMain");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.CveRol).HasColumnName("cve_rol");
            entity.Property(e => e.CveRolcon).HasColumnName("CVE_ROLCON");
            entity.Property(e => e.CveRoliso).HasColumnName("CVE_ROLISO");
            entity.Property(e => e.CveUsuPaqmex).HasColumnName("cve_UsuPaqmex");
            entity.Property(e => e.Ejecta).HasColumnName("EJECTA");
            entity.Property(e => e.Email)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.NomUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_usuario");
            entity.Property(e => e.Pasword)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("pasword");
            entity.Property(e => e.Titulo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("titulo");
            entity.Property(e => e.TodosEstatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Usuario)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("usuario");
        });

        modelBuilder.Entity<TbUuidPac>(entity =>
        {
            entity.HasKey(e => e.Uuid);

            entity.ToTable("tb_UuidPac");

            entity.Property(e => e.Uuid)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("uuid");
            entity.Property(e => e.AcuseCancela).IsUnicode(false);
            entity.Property(e => e.Datos)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.DescEstatusCancela)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("desc_EstatusCancela");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("fechaAlta");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaTimbre).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbUuidPacOld>(entity =>
        {
            entity.HasKey(e => e.Uuid);

            entity.ToTable("tb_UuidPac_old");

            entity.Property(e => e.Uuid)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("uuid");
            entity.Property(e => e.Datos)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("fechaAlta");
            entity.Property(e => e.FechaTimbre).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbUuidPrueba>(entity =>
        {
            entity.HasKey(e => e.Uuid);

            entity.ToTable("tb_UuidPRUEBA");

            entity.Property(e => e.Uuid)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("uuid");
            entity.Property(e => e.Datos)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.DescEstatusCancela)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("desc_EstatusCancela");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("fechaAlta");
            entity.Property(e => e.FechaCancela).HasColumnType("datetime");
            entity.Property(e => e.FechaTimbre).HasColumnType("datetime");
        });

        modelBuilder.Entity<TbViaje>(entity =>
        {
            entity.HasKey(e => e.CveViaje);

            entity.ToTable("tb_Viaje");

            entity.HasIndex(e => new { e.CveViaje, e.Foraneo }, "IX_tb_Viaje_VF");

            entity.HasIndex(e => e.Liquidado, "idx_tb_viaje_liq");

            entity.Property(e => e.CveViaje)
                .ValueGeneratedNever()
                .HasColumnName("cve_viaje");
            entity.Property(e => e.CveAyudante1).HasColumnName("CVE_AYUDANTE1");
            entity.Property(e => e.CveAyudante2).HasColumnName("CVE_AYUDANTE2");
            entity.Property(e => e.CveAyudante3).HasColumnName("CVE_AYUDANTE3");
            entity.Property(e => e.CveCamion).HasColumnName("Cve_camion");
            entity.Property(e => e.CveDestino).HasColumnName("CVE_DESTINO");
            entity.Property(e => e.CveOfiDes).HasColumnName("cve_OfiDes");
            entity.Property(e => e.CveOfiOri).HasColumnName("cve_OfiOri");
            entity.Property(e => e.CveOperador).HasColumnName("Cve_Operador");
            entity.Property(e => e.CveRuta).HasColumnName("Cve_Ruta");
            entity.Property(e => e.CveRutaaut).HasColumnName("CVE_RUTAAUT");
            entity.Property(e => e.DescCamion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("desc_camion");
            entity.Property(e => e.DescDestino)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("DESC_DESTINO");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Fecha2)
                .HasColumnType("datetime")
                .HasColumnName("FECHA2");
            entity.Property(e => e.Fecha3)
                .HasColumnType("datetime")
                .HasColumnName("FECHA3");
            entity.Property(e => e.Fecha4)
                .HasColumnType("datetime")
                .HasColumnName("FECHA4");
            entity.Property(e => e.Foraneo).HasColumnName("FORANEO");
            entity.Property(e => e.HoraAct)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NomAyudante1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_AYUDANTE1");
            entity.Property(e => e.NomAyudante2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_AYUDANTE2");
            entity.Property(e => e.NomAyudante3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_AYUDANTE3");
            entity.Property(e => e.NomOperador)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_operador");
            entity.Property(e => e.UsuAutoriza)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbViajeDetalle>(entity =>
        {
            entity.HasKey(e => e.CveViajeDet);

            entity.ToTable("tb_ViajeDetalle");

            entity.HasIndex(e => new { e.CveViaje, e.CveGuia }, "IX_TB_ViajeDetalle_VG");

            entity.HasIndex(e => e.CveViaje, "IX_tb_ViajeDetalle_CV");

            entity.HasIndex(e => new { e.CveViaje, e.CveGuiaestatus }, "IX_tb_ViajeDetalle_VGE");

            entity.Property(e => e.CveViajeDet)
                .ValueGeneratedNever()
                .HasColumnName("cve_ViajeDet");
            entity.Property(e => e.CveGuia).HasColumnName("cve_guia");
            entity.Property(e => e.CveGuiaestatus).HasColumnName("CVE_GUIAESTATUS");
            entity.Property(e => e.CveViaje).HasColumnName("cve_viaje");
            entity.Property(e => e.NomUsuVerifica)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_UsuVerifica");
        });

        modelBuilder.Entity<TbZona>(entity =>
        {
            entity.HasKey(e => e.CveZona).HasName("PK_tb_zonas");

            entity.ToTable("tb_zona");

            entity.Property(e => e.CveZona)
                .ValueGeneratedNever()
                .HasColumnName("cve_zona");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("abreviatura");
            entity.Property(e => e.Bloque).HasColumnName("bloque");
            entity.Property(e => e.CveOficina).HasColumnName("cve_oficina");
            entity.Property(e => e.DescZona)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("desc_zona");
            entity.Property(e => e.Orden).HasColumnName("orden");
        });

        modelBuilder.Entity<TbZonaHorario>(entity =>
        {
            entity.HasKey(e => e.CveZonaHorario);

            entity.ToTable("tb_ZonaHorario");

            entity.Property(e => e.CveZonaHorario)
                .ValueGeneratedNever()
                .HasColumnName("cve_ZonaHorario");
            entity.Property(e => e.DescZonaHorario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("desc_ZonaHorario");
            entity.Property(e => e.Horas).HasColumnName("horas");
            entity.Property(e => e.MasMenos)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<VmCartaPorteChofer>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteChofer");

            entity.Property(e => e.ApellidoChofer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Licencia)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NombreChofer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("RFC");
        });

        modelBuilder.Entity<VmCartaPorteClaveProdServ>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteClaveProdServ");

            entity.Property(e => e.Clave)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(476)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
        });

        modelBuilder.Entity<VmCartaPorteGuiaDetalle>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteGuiaDetalle");

            entity.Property(e => e.ClaveSat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ClaveSAT");
            entity.Property(e => e.CveMaterialPeligroso)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Embalaje)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.NoGuia)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VmCartaPorteGuium>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteGuia");

            entity.Property(e => e.MetodoPago)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.NoGuia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NombreDes)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.NombreRem)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Rfcdes)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RFCDes");
            entity.Property(e => e.Rfcrem)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("RFCRem");
            entity.Property(e => e.UsoCfdi)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VmCartaPorteRemolque>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteRemolque");

            entity.Property(e => e.IdRemolque)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Marca)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Modelo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Placa)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Serie)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VmCartaPorteUbicacionDestino>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteUbicacionDestino");

            entity.Property(e => e.Calle)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Colonia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Localidad)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Municipio)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NombreUbicacion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Pais)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TipoUbicacion)
                .HasMaxLength(7)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VmCartaPorteUbicacionOrigen>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteUbicacionOrigen");

            entity.Property(e => e.Calle)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Colonia)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Localidad)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Municipio)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NombreUbicacion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NumeroExterior)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Pais)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.TipoUbicacion)
                .HasMaxLength(6)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VmCartaPorteUnidad>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteUnidad");

            entity.Property(e => e.Aseguradora)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ConfigVehicular)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
            entity.Property(e => e.CveOperador).HasColumnName("cve_Operador");
            entity.Property(e => e.CveTipoCarroSat).HasColumnName("cve_TipoCarroSAT");
            entity.Property(e => e.Marca)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Modelo)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.NoPoliza)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NombreUnidad)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NumPermisoSct)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NumPermisoSCT");
            entity.Property(e => e.PermSct)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PermSCT");
            entity.Property(e => e.Placa)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Serie)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VmCartaPorteViaje>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vmCartaPorteViaje");

            entity.Property(e => e.Chofer)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
            entity.Property(e => e.Destino)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
            entity.Property(e => e.FechaSalida).HasColumnType("datetime");
            entity.Property(e => e.Origen)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Unidad)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
