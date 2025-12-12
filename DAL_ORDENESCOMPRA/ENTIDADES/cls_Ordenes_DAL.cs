using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace DAL_ORDENESCOMPRA.ENTIDADES
{
    public class cls_Ordenes_DAL
    {
        #region Variables Privadas
        private int _iIdOrden;//agregado//
        private string _sSolicitante;//agregado//
        private int _iDiasCredito;//Corregido//
        private DateTime _dFechaOrden;//agregado//
        private int _iIdProveedor;//agregado//
        private int _iTipoOrden;//agregado//
        private string _sDescripcion;//agregado//
        private string _sEstado;//agregado//
        private string _sValorScalar, _sAXN, _sMSJError;//agregado//
        private DataTable _dtDatos, _dtParametros;//agregado//
        private int _iIdUsuarioGlobal;//agregado//


        #endregion

        #region Variables Públicas o Constructores
        public int iIdOrden { get => _iIdOrden; set => _iIdOrden = value; }//agregado//
        public string sSolicitante { get => _sSolicitante; set => _sSolicitante = value; }//agregado//
        public int iDiasCredito { get => _iDiasCredito; set => _iDiasCredito = value; }//corregido
        public DateTime dFechaOrden { get => _dFechaOrden; set => _dFechaOrden = value; }//agregado//
        public int iIdProveedor { get => _iIdProveedor; set => _iIdProveedor = value; }//agregado//
        public int iTipoOrden { get => _iTipoOrden; set => _iTipoOrden = value; }//agregado//
        public string sDescripcion { get => _sDescripcion; set => _sDescripcion = value; }//agregado//
        public string sEstado { get => _sEstado; set => _sEstado = value; }//agregado//
        public string sValorScalar { get => _sValorScalar; set => _sValorScalar = value; }//agregado//
        public string sAXN { get => _sAXN; set => _sAXN = value; }//agregado//
        public string sMSJError { get => _sMSJError; set => _sMSJError = value; }//agregado//
        public DataTable dtDatos { get => _dtDatos; set => _dtDatos = value; }//agregado//
        public DataTable dtParametros { get => _dtParametros; set => _dtParametros = value; }//agregado//
        public int iIdUsuarioGlobal { get => _iIdUsuarioGlobal; set => _iIdUsuarioGlobal = value; }//agregado//

        #endregion
    }
}
