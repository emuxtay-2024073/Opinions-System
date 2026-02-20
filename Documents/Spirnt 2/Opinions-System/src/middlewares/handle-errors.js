export const handleErrors = (error, req, res, next) => {
  console.error('✗ Error:', error);

  if (error.name === 'ValidationError') {
    const messages = Object.values(error.errors).map((e) => e.message);
    return res.status(400).json({
      success: false,
      message: 'Error de validación',
      errors: messages,
    });
  }

  if (error.code === 11000) {
    const field = Object.keys(error.keyPattern)[0];
    return res.status(409).json({
      success: false,
      message: `El ${field} ya está registrado`,
    });
  }

  if (error.name === 'JsonWebTokenError') {
    return res.status(403).json({
      success: false,
      message: 'Token inválido',
    });
  }

  res.status(error.status || 500).json({
    success: false,
    message: error.message || 'Error interno del servidor',
  });
};
